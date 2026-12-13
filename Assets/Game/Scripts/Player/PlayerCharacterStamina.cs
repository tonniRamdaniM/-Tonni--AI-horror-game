using System.Collections;
using UnityEngine;

public class PlayerCharacterStamina : MonoBehaviour
{
    [SerializeField]
    private PlayerCharacterMovement _characterMovement;

    [SerializeField]
    private float _maxStamina = 100;
    
    [SerializeField]
    private float _sprintStaminaCost = 20;

    [SerializeField]
    private float _staminaRegenValue = 20;

    [SerializeField]
    private AudioSource _breathingAudio;

    private float _currentStamina;


    private Coroutine _stopRegenStaminaCoroutine;

    private bool _isWaitingRegenStamina;


    //private void Awake()
    //{
    //    _currentStamina = _maxStamina;
    //    // SetStamina fill dari staminaUI

    //    HUDManager.Instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);
    //}

    private void Start()
    {
        _currentStamina = _maxStamina;
        // SetStamina fill dari staminaUI

        HUDManager.Instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);
    }

    public void CalculateStamina()
    {
        if(_characterMovement.IsSprint)
        {
            
            if(_stopRegenStaminaCoroutine != null)
            {
                StopCoroutine(_stopRegenStaminaCoroutine);
                _stopRegenStaminaCoroutine = null;
            }

            _isWaitingRegenStamina = false;



            // Pengurangan stamina
            if(_currentStamina > 0)
            {
                _currentStamina = _currentStamina - _sprintStaminaCost * Time.deltaTime;
            }
            else
            {
                _characterMovement.SetSprint(false);
            }
        } 
        else
        {
            // regenerasi stamina

            if (_currentStamina < _maxStamina)
            {
                _currentStamina = _currentStamina + _staminaRegenValue * Time.deltaTime;
            }
            else if(_isWaitingRegenStamina == false)
            {
                _stopRegenStaminaCoroutine = StartCoroutine(StopRegenStaminaWait());
                _isWaitingRegenStamina = true;
            }
            
        }

       

        _currentStamina = Mathf.Clamp(_currentStamina, 0, _maxStamina);

        // setstaminaUi dari stamina
        HUDManager.Instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);

        _breathingAudio.volume = 1 - (_currentStamina / _maxStamina);
    }

    private void Update()
    {
        CalculateStamina();
    } 


    private IEnumerator StopRegenStaminaWait()
    {
        yield return new WaitForSeconds(1f);
        // menyembunyikan stamina bar
        HUDManager.Instance.StaminaUI.SetVisible(false);
    }    


}
