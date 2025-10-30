using UnityEngine;

public class Keeper : Point
{
    public BuildManager buildManager;
    private Animator animator;


    void Start()
    {
        buildManager.OnItemBuilt += HandleItemBuilt;
        animator = GetComponent<Animator>();
    }

    void OnDestroy()
    {
        buildManager.OnItemBuilt -= HandleItemBuilt;
    }

    private void HandleItemBuilt(BuildableItem item, GameObject obj)
    {
        animator.SetTrigger("Build");
    }
}
