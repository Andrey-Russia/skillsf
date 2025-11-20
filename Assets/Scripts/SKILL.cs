using UnityEngine;
using UnityEngine.UI;

public class SKILL : MonoBehaviour
{
    public Button[] abilityButtons;
    public GameObject targetObject;
    public float[] cooldownTimes = new float[3];

    private bool[] isOnCooldown = new bool[3];
    private float[] cooldownTimers = new float[3];

    void Start()
    {
        for (int i = 0; i < abilityButtons.Length; i++)
        {
            int index = i;
            abilityButtons[i].onClick.AddListener(() => UseAbility(index));
        }
    }

    void Update()
    {
        for (int i = 0; i < cooldownTimers.Length; i++)
        {
            if (isOnCooldown[i])
            {
                cooldownTimers[i] -= Time.deltaTime;
                if (cooldownTimers[i] <= 0)
                {
                    isOnCooldown[i] = false;
                    abilityButtons[i].interactable = true;
                }
            }
        }
    }

    void UseAbility(int index)
    {
        if (!isOnCooldown[index])
        {
            isOnCooldown[index] = true;
            cooldownTimers[index] = cooldownTimes[index];
            abilityButtons[index].interactable = false;
            targetObject.GetComponent<Renderer>().material.color = Random.ColorHSV();
        }
    }
}
