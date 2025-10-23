using UnityEngine;

public class VanMonoBeha : MonoBehaviour
{
    protected virtual void Resert()
    {
        this.LoadComponents();
        this.ResetValue();
    }
    protected virtual void Awake()
    {
        this.LoadComponents();
    }
    protected virtual void LoadComponents()
    {


    }
    protected virtual void ResetValue()
    {

    }
    protected virtual void Start()
    {

    }
}
