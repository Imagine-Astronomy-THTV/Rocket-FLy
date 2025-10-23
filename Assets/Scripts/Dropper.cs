using UnityEngine;

public class Dropper : VanMonoBeha
{
    [SerializeField]float timetoDrop = 3f;

    [SerializeField] Rigidbody rigibody;
    protected override void Start()
    {
        base.Start();
        this.LoadComponents();

    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadRigibody();

    }
    protected void LoadRigibody()
    {
        if (this.rigibody != null) return;
        this.rigibody = GetComponent<Rigidbody>();  
    }

    private void Update()
    {
        if (Time.time < timetoDrop) this.rigibody.useGravity = false;
         else   this.rigibody.useGravity = true;
        
    }
}
