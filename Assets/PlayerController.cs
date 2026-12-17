using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Components;

public class PlayerController : NetworkBehaviour
{
    public float moveSpeed;
    public float gravity = -9.81f;
    public float jumpForce = 5f;
    private float verticalVelocity;
    private CharacterController characterController;
   
    [SerializeField] private GameObject characterCamra;
    
    

    private void Awake()
    {
      
        characterCamra.SetActive(false); 

    }



    private void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    public override void OnNetworkSpawn()
    {
        characterCamra.SetActive(IsOwner);
    }

    public override void OnNetworkDespawn()
    {
        characterCamra.SetActive(false);
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 input = new Vector3(horizontal, 0, vertical);
        input = Vector3.ClampMagnitude(input, 1f);

        

        Camera mainCamera = Camera.main;

        Vector3 forward = mainCamera.transform.forward;
        Vector3 right = mainCamera.transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

       
        
        Vector3 moveDirection = forward * input. z+  right * input.x;


   



        if (characterController.isGrounded)
        {
            verticalVelocity = -2f;
            if (Input.GetKeyDown(KeyCode.Space))
            {
                verticalVelocity = jumpForce;
            }
        }
       else
        {
            verticalVelocity += gravity * Time.deltaTime;

            Mathf.Clamp(verticalVelocity, -1000f, 1000f);
        }



        moveDirection.y = verticalVelocity;
        

        
        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);





    }
}