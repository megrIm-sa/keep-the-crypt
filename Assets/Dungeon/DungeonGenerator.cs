using System.Collections.Generic;
using UnityEngine;
using System.Linq;

/// <summary>
/// Генератор подземелья с рандомной стороной лифтов и двумя типами комнат для спавна и хранителя.
/// left/rightLiftRoomPrefab - для лифтов, left/rightStartRoomPrefab - для спавна, left/rightKeeperRoomPrefab - для хранителя.
/// </summary>
public class DungeonGenerator : MonoBehaviour
{
    [Header("Room Prefabs")]
    public Room startRoomPrefabLeft;     // Спавн на левом конце этажа 0
    public Room startRoomPrefabRight;    // Спавн на правом конце этажа 0
    public Room keeperRoomPrefabLeft;    // Хранитель на левом конце последнего этажа
    public Room keeperRoomPrefabRight;   // Хранитель на правом конце последнего этажа
    public Room leftLiftRoomPrefab;      // Лифт на левом конце этажа
    public Room rightLiftRoomPrefab;     // Лифт на правом конце этажа
    public List<Room> randomRoomPrefabs;

    [Header("Generation Parameters")]
    public int minTotalRooms = 12;       // Минимальное общее количество комнат
    public int maxTotalRooms = 18;       // Максимальное общее количество комнат
    public float roomOffsetX = 40f;      // Горизонтальное смещение между комнатами
    public float floorOffsetY = 25f;     // Вертикальное смещение между этажами

    [Header("References")]
    public Transform generatedParent;
    public BuildManager buildManager;
    public Point spawnPoint;             // Точка спавна игрока из начальной комнаты
    public List<Point> pathPoints;       // Упорядоченный путь от спавна до хранителя

    public List<Point> allPoints = new List<Point>();
    private List<LiftPoint> liftPointsDown = new List<LiftPoint>();  // Лифты вниз (этаж 0..floors-2)
    private List<LiftPoint> liftPointsUp = new List<LiftPoint>();    // Лифты вверх (этаж 1..floors-1)
    private List<List<Room>> roomsByFloor = new List<List<Room>>();  // Комнаты каждого этажа
    private List<bool> liftSideRight = new List<bool>();             // true=лифт вниз справа, false=слева

    public void GenerateDungeon()
    {
        if (startRoomPrefabLeft == null || startRoomPrefabRight == null ||
            keeperRoomPrefabLeft == null || keeperRoomPrefabRight == null ||
            leftLiftRoomPrefab == null || rightLiftRoomPrefab == null || randomRoomPrefabs.Count == 0)
        {
            Debug.LogError("Не заданы обязательные префабы!");
            return;
        }

        allPoints.Clear();
        liftPointsDown.Clear();
        liftPointsUp.Clear();
        roomsByFloor.Clear();
        liftSideRight.Clear();
        spawnPoint = null;
        pathPoints = null;

        int totalRooms = Random.Range(minTotalRooms, maxTotalRooms + 1);
        int minFloors = 2;
        int maxFloors = Mathf.Min(5, totalRooms / 3);
        int floors = Random.Range(minFloors, maxFloors + 1);

        List<int> roomsBetweenPerFloor = DistributeRooms(totalRooms, floors);
        Room previousRoom = null;

        for (int floor = 0; floor < floors; floor++)
        {
            List<Room> currentFloorRooms = new();
            roomsByFloor.Add(currentFloorRooms);

            Vector3 floorPosition = Vector3.down * floorOffsetY * floor;
            int roomsBetween = roomsBetweenPerFloor[floor];
            bool liftDownRight = false;

            if (floor < floors - 1)
            {
                liftDownRight = Random.value > 0.5f;
                liftSideRight.Add(liftDownRight);
            }

            GenerateFloor(floor, floors, floorPosition, roomsBetween, liftDownRight, currentFloorRooms, ref previousRoom);
        }

        AlignLifts();
        LinkLifts();
        AssignBuildManagerToKeeper();
        GeneratePath(); // Формируем путь после генерации и связывания лифтов

        if (spawnPoint == null)
        {
            Debug.LogWarning("Точка спавна не найдена в начальной комнате!");
        }
        if (pathPoints == null || pathPoints.Count == 0)
        {
            Debug.LogWarning("Массив pathPoints пуст!");
        }
        else if (pathPoints[0] != spawnPoint)
        {
            Debug.LogWarning("Первая точка в pathPoints не совпадает с spawnPoint!");
        }
        if (!pathPoints.OfType<Keeper>().Any())
        {
            Debug.LogWarning("Точка Keeper не найдена в pathPoints!");
        }

        Debug.Log($"Генерация завершена: {floors} этажей, {totalRooms} комнат, {pathPoints?.Count ?? 0} точек пути.");
    }

    private void AssignBuildManagerToKeeper()
    {
        if (buildManager == null)
        {
            Debug.LogWarning("BuildManager не назначен в инспекторе!");
            return;
        }

        var lastFloor = roomsByFloor.LastOrDefault();
        if (lastFloor == null || lastFloor.Count == 0)
        {
            Debug.LogWarning("Не найдена последняя комната для Keeper!");
            return;
        }

        Room keeperRoom = lastFloor.Last();
        var keeper = keeperRoom.points.OfType<Keeper>().FirstOrDefault();
        if (keeper != null)
        {
            keeper.buildManager = buildManager;
            Debug.Log("BuildManager назначен Keeper’у.");
        }
        else
        {
            Debug.LogWarning("Keeper не найден в последней комнате!");
        }
    }

    private List<int> DistributeRooms(int totalRooms, int floors)
    {
        List<int> roomsBetweenPerFloor = new List<int>();
        int remainingRooms = totalRooms - floors * 2;
        int minRoomsBetween = 1;

        for (int i = 0; i < floors; i++)
        {
            roomsBetweenPerFloor.Add(minRoomsBetween);
            remainingRooms -= minRoomsBetween;
        }

        while (remainingRooms > 0)
        {
            int floorIndex = Random.Range(0, floors);
            roomsBetweenPerFloor[floorIndex]++;
            remainingRooms--;
        }

        return roomsBetweenPerFloor;
    }

    private void GenerateFloor(int floor, int totalFloors, Vector3 floorPosition, int roomsBetween,
        bool liftDownRight, List<Room> currentFloorRooms, ref Room previousRoom)
    {
        Room leftPrefab, rightPrefab;
        bool isFirstFloor = (floor == 0);
        bool isLastFloor = (floor == totalFloors - 1);

        if (liftDownRight || isLastFloor)
        {
            leftPrefab = isFirstFloor ? startRoomPrefabLeft : leftLiftRoomPrefab;
            rightPrefab = isLastFloor ? keeperRoomPrefabRight : rightLiftRoomPrefab;

            // Левая комната
            Room leftRoom = Instantiate(leftPrefab, floorPosition, Quaternion.identity, generatedParent);
            allPoints.AddRange(leftRoom.points);
            currentFloorRooms.Add(leftRoom);
            previousRoom = leftRoom;

            if (isFirstFloor)
            {
                spawnPoint = leftRoom.points.FirstOrDefault(p => p is not LiftPoint && p is not Keeper);
            }

            if (!isFirstFloor)
            {
                var liftUp = leftRoom.points.OfType<LiftPoint>().FirstOrDefault();
                if (liftUp != null)
                {
                    liftPointsUp.Add(liftUp);
                    liftUp.onlyOnRetreat = true;
                }
                else
                {
                    Debug.LogError($"Лифт вверх на этаже {floor} (слева) не найден!");
                }
            }

            // Случайные комнаты
            for (int i = 0; i < roomsBetween; i++)
            {
                Room randomRoom = Instantiate(randomRoomPrefabs[Random.Range(0, randomRoomPrefabs.Count)], generatedParent);
                PositionRoom(previousRoom, randomRoom);
                allPoints.AddRange(randomRoom.points);
                currentFloorRooms.Add(randomRoom);
                previousRoom = randomRoom;
            }

            // Правая комната
            Room rightRoom = Instantiate(rightPrefab, generatedParent);
            PositionRoom(previousRoom, rightRoom);
            allPoints.AddRange(rightRoom.points);
            currentFloorRooms.Add(rightRoom);

            if (!isLastFloor)
            {
                var liftDown = rightRoom.points.OfType<LiftPoint>().FirstOrDefault();
                if (liftDown != null)
                {
                    liftPointsDown.Add(liftDown);
                    liftDown.onlyOnRetreat = false;
                }
                else
                {
                    Debug.LogError($"Лифт вниз на этаже {floor} (справа) не найден!");
                }
            }
        }
        else
        {
            leftPrefab = isLastFloor ? keeperRoomPrefabLeft : leftLiftRoomPrefab;
            rightPrefab = isFirstFloor ? startRoomPrefabRight : rightLiftRoomPrefab;

            // Левая комната
            Room leftRoom = Instantiate(leftPrefab, floorPosition, Quaternion.identity, generatedParent);
            allPoints.AddRange(leftRoom.points);
            currentFloorRooms.Add(leftRoom);
            previousRoom = leftRoom;

            if (!isLastFloor)
            {
                var liftDown = leftRoom.points.OfType<LiftPoint>().FirstOrDefault();
                if (liftDown != null)
                {
                    liftPointsDown.Add(liftDown);
                    liftDown.onlyOnRetreat = false;
                }
                else
                {
                    Debug.LogError($"Лифт вниз на этаже {floor} (слева) не найден!");
                }
            }

            // Случайные комнаты
            for (int i = 0; i < roomsBetween; i++)
            {
                Room randomRoom = Instantiate(randomRoomPrefabs[Random.Range(0, randomRoomPrefabs.Count)], generatedParent);
                PositionRoom(previousRoom, randomRoom);
                allPoints.AddRange(randomRoom.points);
                currentFloorRooms.Add(randomRoom);
                previousRoom = randomRoom;
            }

            // Правая комната
            Room rightRoom = Instantiate(rightPrefab, generatedParent);
            PositionRoom(previousRoom, rightRoom);
            allPoints.AddRange(rightRoom.points);
            currentFloorRooms.Add(rightRoom);

            if (isFirstFloor)
            {
                spawnPoint = rightRoom.points.FirstOrDefault(p => p is not LiftPoint && p is not Keeper);
            }

            if (!isFirstFloor)
            {
                var liftUp = rightRoom.points.OfType<LiftPoint>().FirstOrDefault();
                if (liftUp != null)
                {
                    liftPointsUp.Add(liftUp);
                    liftUp.onlyOnRetreat = true;
                }
                else
                {
                    Debug.LogError($"Лифт вверх на этаже {floor} (справа) не найден!");
                }
            }
        }
    }

    private void GeneratePath()
    {
        pathPoints = new List<Point>();
        if (spawnPoint == null)
        {
            Debug.LogError("spawnPoint не установлен!");
            return;
        }

        // Проходим по каждому этажу
        for (int floor = 0; floor < roomsByFloor.Count; floor++)
        {
            bool isFirstFloor = (floor == 0);
            bool isLastFloor = (floor == roomsByFloor.Count - 1);
            bool liftDownRight = liftSideRight.Count > floor ? liftSideRight[floor] : false;

            // Получаем комнаты этажа
            var floorRooms = roomsByFloor[floor];

            // Собираем все точки этажа
            List<Point> floorPoints = new List<Point>();
            foreach (var room in floorRooms)
            {
                var points = room.points;
                if (isFirstFloor)
                {
                    // На первом этаже добавляем spawnPoint и исключаем LiftPoint
                    floorPoints.AddRange(points.Where(p => p == spawnPoint || (p is not LiftPoint && p is not Keeper)));
                }
                else if (isLastFloor)
                {
                    // На последнем этаже добавляем Keeper и исключаем другие точки, кроме LiftPoint
                    floorPoints.AddRange(points.Where(p => p is Keeper || p is LiftPoint));
                }
                else
                {
                    // На промежуточных этажах добавляем все точки, кроме Keeper
                    floorPoints.AddRange(points.Where(p => p is not Keeper));
                }
            }

            // Сортируем точки по X для логичного движения слева направо
            floorPoints = floorPoints.OrderBy(p => p.transform.position.x).ToList();

            // Добавляем точки этажа в путь
            if (isFirstFloor)
            {
                // На первом этаже начинаем с spawnPoint
                if (spawnPoint != null && floorPoints.Contains(spawnPoint))
                {
                    pathPoints.Add(spawnPoint);
                    floorPoints.Remove(spawnPoint);
                    pathPoints.AddRange(floorPoints);
                }
            }
            else
            {
                // Для остальных этажей начинаем с liftUp
                var liftUp = liftPointsUp.Count > floor - 1 ? liftPointsUp[floor - 1] : null;
                if (liftUp != null && floorPoints.Contains(liftUp))
                {
                    pathPoints.Add(liftUp);
                    floorPoints.Remove(liftUp);
                }
                pathPoints.AddRange(floorPoints);
            }

            // Добавляем liftDown и связанный liftUp (если не последний этаж)
            if (!isLastFloor)
            {
                var liftDown = liftPointsDown.Count > floor ? liftPointsDown[floor] : null;
                if (liftDown != null)
                {
                    pathPoints.Add(liftDown);
                    // Добавляем связанный liftUp с этажа floor+1
                    var nextLiftUp = liftDown.destinationPoint;
                    if (nextLiftUp != null)
                    {
                        pathPoints.Add(nextLiftUp);
                    }
                    else
                    {
                        Debug.LogWarning($"Связанный liftUp для liftDown на этаже {floor} не найден!");
                    }
                }
            }
        }
    }

    private void PositionRoom(Room previous, Room current)
    {
        if (previous == null || current == null) return;

        current.transform.position = Vector3.zero;
        Vector3 offset = previous.connectorOut.position - current.connectorIn.position;
        offset += Vector3.right * roomOffsetX;
        current.transform.position += offset;
    }

    private void AlignLifts()
    {
        for (int floor = 1; floor < roomsByFloor.Count; floor++)
        {
            var prevRooms = roomsByFloor[floor - 1];
            Room prevLiftRoom = liftSideRight[floor - 1] ? prevRooms[prevRooms.Count - 1] : prevRooms[0];
            var liftDown = prevLiftRoom.points.OfType<LiftPoint>().FirstOrDefault();

            var currRooms = roomsByFloor[floor];
            Room currLiftRoom = liftSideRight[floor - 1] ? currRooms[currRooms.Count - 1] : currRooms[0];
            var liftUp = currLiftRoom.points.OfType<LiftPoint>().FirstOrDefault();

            if (liftDown == null || liftUp == null)
            {
                Debug.LogWarning($"Не удалось выровнять лифты между этажами {floor - 1} и {floor}");
                continue;
            }

            float deltaX = liftDown.transform.position.x - liftUp.transform.position.x;
            foreach (var room in currRooms)
            {
                room.transform.position += new Vector3(deltaX, 0, 0);
            }

            Debug.Log($"Выровнены лифты {floor - 1}->{floor}: deltaX={deltaX:F1}");
        }
    }

    private void LinkLifts()
    {
        int numLifts = Mathf.Min(liftPointsDown.Count, liftPointsUp.Count);
        for (int i = 0; i < numLifts; i++)
        {
            var down = liftPointsDown[i];
            var up = liftPointsUp[i];
            down.destinationPoint = up;
            up.destinationPoint = down;
        }
    }
}