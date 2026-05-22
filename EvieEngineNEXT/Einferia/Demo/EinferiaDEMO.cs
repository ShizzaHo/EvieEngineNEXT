using System.Collections;
using EvieEngineNEXT.Einferia;
using UnityEngine;

public class EinferiaDEMO : MonoBehaviour
{
    public string needDialogName;

    private GameObject redCube;
    private bool redCubeVisible;

    void Start()
    {
        //ForDemo
        redCube = GameObject.Find("AccentRedCube");
        
        //External Functions
        
        EinferiaManager.Instance.ExternalFunctionSubscribe("ShowCube", () => //DEMO1
        {
            Debug.Log("Сейчас полетит кубик!!!");
            redCube.GetComponent<Rigidbody>().isKinematic = false;
        });
        
        EinferiaManager.Instance.ExternalFunctionSubscribe("StartGame", () => //DEMO3
        {
            StartCoroutine(StartGameDemo3());
        });
        
        EinferiaManager.Instance.ExternalFunctionSubscribe("StopGame", () => //DEMO3
        {
            StopAllCoroutines();
        });
        
        //Conditions

        EinferiaManager.Instance.ConditionSubscribe("CheckCubeVisible", () => //DEMO3
        {
            Debug.Log("Проверка вернула следующее значение: " + redCubeVisible);
            return redCubeVisible;
        });
        
        //Starting dialog after subscribing!!!
        
        EinferiaManager.Instance.StartDialog(needDialogName);
    }

    IEnumerator StartGameDemo3()
    {
        while (true)
        {
            redCube.SetActive(false);
            redCubeVisible = false;

            yield return new WaitForSeconds(Random.Range(0.5f, 1f));

            redCube.SetActive(true);
            redCubeVisible = true;

            yield return new WaitForSeconds(Random.Range(0.5f, 1f));
        }
    }
}
