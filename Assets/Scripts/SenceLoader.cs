using UnityEngine;

public class SceneLoader : MonoBehaviour
{
    //UI의 각 버튼을 누르면 정해진 씬으로 이동하도록 함.
    public void LoadEquipmentScene()
    {
        if (UpgradePopupManager.IsUpgradeInProgress)
            return;

        SceneFadeTransition.LoadScene("EquipmentScene");
    }

    public void LoadStoreScene()
    {
        if (UpgradePopupManager.IsUpgradeInProgress)
            return;

        SceneFadeTransition.LoadScene("StoreScene");
    }

    public void LoadBattleScene()
    {
        if (UpgradePopupManager.IsUpgradeInProgress)
            return;

        SceneFadeTransition.LoadScene("BattleScene");
    }
    public void ReturnToMainMap()
    {
        if (UpgradePopupManager.IsUpgradeInProgress)
            return;

        SceneFadeTransition.LoadScene("Mainmap");
    }
}
