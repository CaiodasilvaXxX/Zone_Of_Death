using UnityEngine;
using UnityEngine.InputSystem;

public class PersonagemControler : MonoBehaviour
{
    private static readonly int WalkForwardHash = Animator.StringToHash("Walk Forward");
    [SerializeField] private Animator animator;
    [SerializeField] private InputAction ataque;
    [SerializeField] private InputAction andar;


    private void Start()
    {
        ataque.Enable();
        ataque.performed += Atacar;
        andar.Enable();
        andar.performed += Andar_performed;

    }

    private void Andar_performed(InputAction.CallbackContext obj)
    {
        throw new System.NotImplementedException();
    }

    private void OnDestroy()
    {
        ataque.Enable();
        ataque.performed -= Atacar;
        ataque.canceled += SoltouAtaque;
    }

    private void SoltouAtaque(InputAction.CallbackContext context)
    {
        Debug.Log("Soltou a tecla");
    }

    public void Atacar(InputAction.CallbackContext context)
    {
        animator.SetTrigger("PunchTrigger");

    }
    public void Andar(InputAction.CallbackContext context)
    {
        animator.SetBool("WalkForwardHash", true);

    }

} 