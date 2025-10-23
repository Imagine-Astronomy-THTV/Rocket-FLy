using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : VanMonoBeha
{
    [Header("InPut Player")]
    [SerializeField] InputAction thurst;
    [SerializeField] InputAction rotation;

    [Header("LUC DAY VA LUC XOAY")]
    [SerializeField] float thurstStrength = 100f;
    [SerializeField] float rotationStrength = 100f;
    [SerializeField] Rigidbody rb;

    [Header("Audio Player")]
    [SerializeField] private AudioClip mainEngine;

    [Header("Effect Player")]
    [SerializeField] private ParticleSystem mainEngineParticles;
    [SerializeField] private ParticleSystem rightThurstParticles;
    [SerializeField] private ParticleSystem leftThurstParticcles;


    protected AudioSource audioSource;

    protected override void Awake()
    {
        base.Awake();
        LoadComponents();
    }
    private void OnEnable()
    {
        thurst.Enable();
        rotation.Enable();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadRigibody();
        this.LoadAudioSource();

    }

    protected void LoadRigibody()
    {
        if (this.rb != null) return;
        this.rb = GetComponent<Rigidbody>();

    }
    protected virtual void LoadAudioSource()
    {
        if (this.audioSource != null) return;
        this.audioSource = GetComponent<AudioSource>();
    }

    private void FixedUpdate() // DUNG CHO VAT LY
    {
        this.ProcessThurst();
        this.ProcessRotation();

    }
    protected void ProcessRotation()
    {
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)
        {
            this.RotateRight();
        }
        else if (rotationInput > 0) {
            this.RotateLeft();

        }
        else
        {
            this.   RotateStop();
        }

    }
    protected void RotateStop()
    {
        rightThurstParticles.Stop();
        leftThurstParticcles.Stop();
    }
    protected void RotateRight()
    {
        ApplyRoation(rotationStrength);
        if (!rightThurstParticles.isPlaying)
            leftThurstParticcles.Stop();
        rightThurstParticles.Play();
    }
    protected void RotateLeft()
    {

        ApplyRoation(-rotationStrength);
        if (!leftThurstParticcles.isPlaying)
            rightThurstParticles.Stop();
        leftThurstParticcles.Play();


    }
    protected void ApplyRoation(float rotationthisFrame)
    {
        this.rb.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationthisFrame * Time.fixedDeltaTime);
        this.rb.freezeRotation = false;

    }
    protected void ProcessThurst()
    {
        if (thurst.IsPressed())
        {
            ThurstStarting();
        }
        else
        {
            ThurstStop();

        }


    }
    protected void ThurstStarting()
    {
        this.rb.AddRelativeForce(Vector3.up * thurstStrength * Time.fixedDeltaTime);
        if (!this.audioSource.isPlaying)
            this.audioSource.PlayOneShot(mainEngine);

        if (!mainEngineParticles.isPlaying)
            mainEngineParticles.Play();
    }
    protected void ThurstStop()
    {
        audioSource.Stop();
        mainEngineParticles.Stop();
    }
        
   

}
