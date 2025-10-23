using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : VanMonoBeha
{
    [SerializeField] protected AudioClip success;
    [SerializeField] protected AudioClip crashes;

    [SerializeField] public bool isControlable = true;
    [SerializeField] private ParticleSystem successParticle;
    [SerializeField] private ParticleSystem crashParticile;

    protected AudioSource audioSource;
    bool isCollidable = true; // khi chet co the dieu khien

    protected override void Start()
    {
        base.Start();
        audioSource = GetComponent<AudioSource>();

    }

 
    protected void OnCollisionEnter(Collision other)
    {
        if (!isControlable) return;
   

        if (other.gameObject.CompareTag(TagNameEnum.Friendly.ToString()))
        {
            Debug.Log("VA PHAI fRIENDLY");


        }
        else if (other.gameObject.CompareTag(TagNameEnum.Finish.ToString()))
        {
            this.NextScene();

        }
        else this.WhenDie();



        //switch (other.gameObject.tag)
        //{
        //    case "Friendly":
        //        Debug.Log("VA PHAI fRIENDLY");
        //        break;
        //    case "Finish":
        //        this.NextScene();             
        //        break;        
        //    default:
        //        this.WhenDie();
        //        break;


        //}

    }

    private void Update()
    {
        this.RespondToDebugKeys();
    }
    protected virtual void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
            this.NextScene();
        else if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            this.isCollidable = !isCollidable;
        }
    }
    protected void NextScene()
    {
        this.audioSource.PlayOneShot(success);
        this.successParticle.Play();
        SceneLoader.instance.LoadLevel();
        GetComponent<Movement>().enabled = false;

    }
    protected void WhenDie()
    {
        this.crashParticile.Play();
        this.audioSource.PlayOneShot(crashes);
        SceneLoader.instance.ReloadLevel();
        GetComponent<Movement>().enabled = false;
    }
    
}
