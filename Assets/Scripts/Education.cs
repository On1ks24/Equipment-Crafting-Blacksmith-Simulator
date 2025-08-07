using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YG;

public class Education : MonoBehaviour
{
    public static Education Instance;

    //public bool IFinishEducation = false;
    //public bool IFinishEducationMultizakaziki = false;
    //public bool IFinishEducationProkachka = false;

    public GameObject Education1;
    public GameObject Education2;
    public GameObject Text1;
    public GameObject Text2;
    public GameObject Text3;
    public GameObject Text4;

    public GameObject MehaLvlImage;
    public GameObject MehaLvlSprite;
    public GameObject MehaSmeltImage;
    public GameObject MehaSmeltSprite;
    void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Update()
    {
        if(!YG2.saves.IFinishEducationMultizakaziki)
        {
            if (ClientManager.Instance.isOrderAccepted && ClientManager.Instance.currentClientData.weapons[ClientManager.Instance.currentClientData.i].Count > 1)
            {
                StartCoroutine(EducationMultizakaz());
            }
        }
        if(!YG2.saves.IFinishEducationProkachka)
        {
            if (YG2.saves.Reputation >= 10)
            {
                StartCoroutine(EducationProkach());
            }
        }
        if(!YG2.saves.IFinishEducation || !YG2.saves.IFinishEducationMultizakaziki || !YG2.saves.IFinishEducationProkachka)
        {
            if(Education1.activeSelf)
            {
                MehaSmeltImage.SetActive(true);
                MehaLvlImage.SetActive(true);
                MehaLvlSprite.SetActive(false);
                MehaSmeltSprite.SetActive(false);
            }
            else
            {
                MehaSmeltImage.SetActive(false);
                MehaLvlImage.SetActive(false);
                MehaLvlSprite.SetActive(true);
                MehaSmeltSprite.SetActive(true);
            }
        }
        else
        {
            MehaLvlImage.gameObject.SetActive(false);
            MehaSmeltImage.gameObject.SetActive(false);
        }
        
    }
    public GameObject multi1;
    public GameObject multi2;
    public GameObject multi3;
    public GameObject multi4;
    public GameObject multi5;
    public GameObject multi6;
    public GameObject multi7;
    public GameObject Text5555;
    IEnumerator EducationMultizakaz()
    {
        YG2.saves.IFinishEducationMultizakaziki = true;
        Education1.SetActive(true);
        Education2.SetActive(true);
        multi1.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        multi1.SetActive(false);
        multi2.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(false);
        multi2.SetActive(false);
        multi3.SetActive(true);
        while (true)
        {
            if (ClientManager.Instance.CurrentListWeaponsDragged[0]!=null)
            {
                break;
            }
            yield return null;
        }
        Education2.SetActive(true);
        multi3.SetActive(false);
        multi4.SetActive(true);
        while (true)
        {
            if (ClientManager.Instance.CurrentPage==2)
            {
                break;
            }
            yield return null;
        }
        multi4.SetActive(false);
        multi5.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(false);
        multi5.SetActive(false);
        multi6.SetActive(true);
        while (true)
        {
            if (ClientManager.Instance.CurrentListWeaponsDragged[1] != null)
            {
                break;
            }
            yield return null;
        }
        Education2.SetActive(true);
        multi6.SetActive(false);
        multi7.SetActive(true);
        yield return new WaitForSeconds(3f);
        multi7.SetActive(false);
        Education2.SetActive(false);
        Education1.SetActive(false);
    }
    public GameObject prokach1;
    public GameObject prokach2;
    public GameObject prokach3;
    public GameObject prokach4;
    public GameObject prokach5;
    public GameObject prokach6;
    public GameObject GoProkach;
    public GameObject master;
    IEnumerator EducationProkach()
    {
        YG2.saves.IFinishEducationProkachka = true;
        Education1.SetActive(true);
        Education2.SetActive(true);
        prokach1.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        prokach1.SetActive(false);
        Education2.SetActive(false);
        prokach2.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(GoProkach))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(true);
        prokach2.SetActive(false);
        prokach3.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(false);
        prokach3.SetActive(false);
        prokach4.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(master))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(true);
        prokach4.SetActive(false);
        prokach5.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        prokach5.SetActive(false);
        prokach6.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        prokach6.SetActive(false);
        Education2.SetActive(false); 
        Education1.SetActive(false);
    }

    public IEnumerator EducationPartOne()
    {
        Education1.SetActive(true);
        Text1.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }

        while (Input.GetMouseButton(0))
        {
            yield return null;
        }

        Text1.SetActive(false);
        Text2.SetActive(true);

        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }

        while (Input.GetMouseButton(0))
        {
            yield return null;
        }

        Text2.SetActive(false);
        Text3.SetActive(true);

        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }

        while (Input.GetMouseButton(0))
        {
            yield return null;
        }

        Text3.SetActive(false);
        Text4.SetActive(true);
    }

    bool IsPointerOverGameObject(GameObject gameObject)
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (RaycastResult result in results)
        {
            if (result.gameObject == gameObject)
            {
                return true;
            }
        }
        return false;
    }
    public GameObject NO;
    public void ForButtonYes()
    {
        StartCoroutine(IWantLearn());
    }
    public void ForButtonNo()
    {
        StartCoroutine(IDontWantLearn());
    }
    public IEnumerator IDontWantLearn()
    {
        Text4.SetActive(false);
        NO.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        NO.SetActive(false);
        Education1.SetActive(false);
        YG2.saves.IFinishEducation = true;
        StartCoroutine(ClientManager.Instance.SpawnClients());
        YG2.saves.money += 2000;
        StartCoroutine(GameManager.Instance.Save());
    }
    public GameObject Text5;
    public GameObject Text6;
    public GameObject Text7;
    public GameObject Text8;
    public GameObject Text9;
    public GameObject Text10;
    public GameObject Text11;
    public GameObject Text12;
    public GameObject Text13;
    public GameObject Text14;
    public GameObject Text15;
    public GameObject Text16;
    public GameObject Text17;
    public GameObject Text18;
    public GameObject Text19;
    public GameObject Text20;
    public GameObject Text21;
    public GameObject Text22;
    public GameObject Text23;
    public GameObject Text24;
    public GameObject Text25;
    public GameObject Text26;
    public GameObject Text27;
    public GameObject Text28;
    public GameObject Text29;
    public GameObject Text30;
    public GameObject Text31;
    public GameObject Text32;
    public GameObject Text33;
    public GameObject Text34;
    public GameObject Text35;
    public GameObject Text36;
    public GameObject Text37;
    public GameObject Text38;
    public GameObject Text39;
    public GameObject Text40;
    public GameObject Text41;
    public GameObject Text42;
    public GameObject Text43;
    public GameObject Text44;
    public GameObject Text45;
    public GameObject Text46;
    public GameObject Text47;
    public GameObject Text48;
    public GameObject Text49;
    public GameObject Text50;
    public GameObject Text51;
    public GameObject Text52;
    public GameObject Text53;
    public GameObject Text54;
    public GameObject Text55;
    public GameObject Text56;
    public IEnumerator IWantLearn()
    {
        Text4.SetActive(false);
        Text5.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text5.SetActive(false);
        Text6.SetActive(true);
        StartCoroutine(ClientManager.Instance.SpawnClients());
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text6.SetActive(false);
        Text7.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text7.SetActive(false);
        Text8.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text8.SetActive(false);
        Text9.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(AcceptPj))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text9.SetActive(false);
        Text10.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(false);
        Text10.SetActive(false);
        Text11.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(GoSmeltingBro))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(true);
        Text11.SetActive(false);
        Text12.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(false);
        Text12.SetActive(false);
        Text13.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(SmeltingManager.Instance.GridForFilters.transform.GetChild(3).gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text13.SetActive(false);
        Text14.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(SmeltingManager.Instance.GridForOther.transform.GetChild(2).gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(true);
        Text14.SetActive(false);
        Text15.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text15.SetActive(false);
        Text16.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text16.SetActive(false);
        Text17.SetActive(true);
        Education2.SetActive(false);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(GoStoreBro))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text17.SetActive(false);
        Text18.SetActive(true);
        Education2.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text18.SetActive(false);
        Text19.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text19.SetActive(false);
        Text20.SetActive(true);
        Education2.SetActive(false);
        YG2.saves.money += 20;
        Button buyDerevo = ShopManager.Instance.content.transform.GetChild(0).gameObject.transform.Find("Button")?.GetComponent<Button>();
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(buyDerevo.gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text20.SetActive(false);
        Text21.SetActive(true);
        YG2.saves.money += 35;
        Button buyUgol = ShopManager.Instance.content.transform.GetChild(1).gameObject.transform.Find("Button")?.GetComponent<Button>();
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(buyUgol.gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text21.SetActive(false);
        Text22.SetActive(true);
        YG2.saves.money += 100;
        Button buyJelezo = ShopManager.Instance.content.transform.GetChild(2).gameObject.transform.Find("Button")?.GetComponent<Button>();
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(buyJelezo.gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(buyJelezo.gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(true);
        Text22.SetActive(false);
        Text23.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text23.SetActive(false);
        Education2.SetActive(false);
        Text24.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(GoSmeltingBro))
            {
                break;
            }
            yield return null;
        }
        SmeltingManager.Instance.FiltersButton(GameManager.Instance.Filters[0]);
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(true);
        Text24.SetActive(false);
        Text25.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text25.SetActive(false);
        Text26.SetActive(true);
        Education2.SetActive(false);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(SmeltingManager.Instance.GridForOther.transform.GetChild(0).gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text26.SetActive(false);
        Text27.SetActive(true);
        Education2.SetActive(false);
        while (true)
        {
            Button PlavitButton11 = SmeltingManager.Instance.GridForOther.transform.GetChild(0).gameObject.transform.Find("Plavit/Button").GetComponent<Button>();
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(PlavitButton11.gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text27.SetActive(false);
        Text28.SetActive(true);
        Education2.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text28.SetActive(false);
        Text29.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text29.SetActive(false);
        Text30.SetActive(true);
        Education2.SetActive(false);
        Image smeltingFillImage = SmeltingManager.Instance.GridForSmelting.transform.GetChild(0).gameObject.transform.Find("Plavit/Image1").GetComponent<Image>();
        while (true)
        {
            if (smeltingFillImage.fillAmount == 1)
            {
                break;
            }
            yield return null;
        }
        Text30.SetActive(false);
        Text31.SetActive(true);
        Education2.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text31.SetActive(false);
        Text32.SetActive(true);
        Education2.SetActive(false);
        Button smeltingFillImage1 = SmeltingManager.Instance.GridForSmelting.transform.GetChild(0).gameObject.transform.Find("Plavit/Button").GetComponent<Button>();
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(smeltingFillImage1.gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text32.SetActive(false);
        Text33.SetActive(true);
        while (true)
        {
            Transform kovka = SmeltingManager.Instance.newElement.transform.Find("Kovka");
            Image image = kovka.GetChild(4).gameObject.transform.Find("BAR_FULL").GetComponent<Image>();
            if(image != null)
            {
                if (image.fillAmount == 1)
                {
                    break;
                }
            }
            yield return null;
        }
        Text33.SetActive(false);
        Text34.SetActive(true);
        Education2.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text34.SetActive(false);
        Text35.SetActive(true);
        Education2.SetActive(false);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(SmeltingManager.Instance.GridForFilters.transform.GetChild(3).gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text35.SetActive(false);
        Text36.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(SmeltingManager.Instance.GridForOther.transform.GetChild(2).gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text36.SetActive(false);
        Text37.SetActive(true);
        while (true)
        {
            Button PlavitButton11 = SmeltingManager.Instance.GridForOther.transform.GetChild(2).gameObject.transform.Find("Plavit/Button").GetComponent<Button>();
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(PlavitButton11.gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text37.SetActive(false);
        Text5555.SetActive(true);
        Image smeltingFillImage2 = SmeltingManager.Instance.GridForSmelting.transform.GetChild(0).gameObject.transform.Find("Plavit/Image1").GetComponent<Image>();
        while (true)
        {
            if (smeltingFillImage2.fillAmount == 1)
            {
                break;
            }
            yield return null;
        }
        Text5555.SetActive(false);
        Text38.SetActive(true);
        Button smeltingFillImage3 = SmeltingManager.Instance.GridForSmelting.transform.GetChild(0).gameObject.transform.Find("Plavit/Button").GetComponent<Button>();
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(smeltingFillImage3.gameObject))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text38.SetActive(false);
        while (true)
        {
            if (YG2.saves.energy !=19)
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text39.SetActive(true);
        Education2.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(false);
        Text39.SetActive(false);
        Text40.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(sborochka))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(true) ;
        Text40.SetActive(false);
        Text41.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(false);
        Text41.SetActive(false);
        Text42.SetActive(true);
        while (true)
        {
            if (AssemblingManager.Instance.selectedBlade!=null)
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text42.SetActive(false);
        Text43.SetActive(true);
        while (true)
        {
            GameObject[] details = GameObject.FindGameObjectsWithTag("detail");
            if (details.Length == AssemblingManager.Instance.selectedBlade.Weapon.Type.Details.Count && (details[1].transform.localPosition==check2 || details[0].transform.localPosition == check2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(true);
        Text43.SetActive(false);
        Text44.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        GameManager.Instance.OreInventory[GameManager.Instance.Ores[0]] += 1;
        GameManager.Instance.MaterialInventory[GameManager.Instance.Materials[0]] += 1;
        SmeltingManager.Instance.nado = 1;
        Text44.SetActive(false);
        Text45.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(false);
        Text45.SetActive(false);
        Text46.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(SOBERI))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(true);
        Text46.SetActive(false);
        Text47.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(false);
        Text47.SetActive(false);
        Text48.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(exit))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text48.SetActive(false);
        Text49.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(GoCounterBro))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(true);
        Text49.SetActive(false);
        Text50.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(false);
        Text50.SetActive(false);
        Text51.SetActive(true);
        while (true)
        {
            if (ClientManager.Instance.CurrentListWeaponsDragged[0]!=null)
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Education2.SetActive(true);
        Text51.SetActive(false);
        Text52.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text52.SetActive(false);
        Text53.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text53.SetActive(false);
        Text54.SetActive(true);
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Education2))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text54.SetActive(false);
        Text55.SetActive(true);
        YG2.saves.IFinishEducation = true;
        while (true)
        {
            if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Otdat))
            {
                break;
            }
            yield return null;
        }
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        Text55.SetActive(false);
        Text56.SetActive(true);
        YG2.saves.money += 2000;
        StartCoroutine(GameManager.Instance.Save());
        yield return new WaitForSeconds(5f);
        Text56.SetActive(false);
        Education2.SetActive(false);
        Education1.SetActive(false);
    }
    public GameObject AcceptPj;
    public GameObject GoSmeltingBro;
    public GameObject GoStoreBro;
    public GameObject sborochka;
    public GameObject SOBERI;
    public GameObject exit;
    public GameObject GoCounterBro;
    Vector3 check2 = new Vector3(-173, -86, 0);
    public GameObject Otdat;
}
