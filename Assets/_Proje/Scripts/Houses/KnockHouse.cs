using System.Collections;
using UnityEngine;

/// <summary>
/// Kilitli ev. Kapısı anahtar ya da maymuncuk ister. İçeride bir dolabın içinden
/// üçer üçer vuruş sesi gelir. O dolabı açınca ev temizlenir (içinde sayfa ve dedektör parçası).
/// </summary>
public class KnockHouse : HouseEvent
{
    public Container knockBox;
    float timer = 2f;
    bool greeted;

    void Start()
    {
        if (knockBox != null) knockBox.OnOpened += Opened;
    }

    void Update()
    {
        if (Solved || Player == null || !GameFlow.IsPlaying || knockBox == null || knockBox.Opened) return;
        float d = Vector3.Distance(Player.transform.position, knockBox.transform.position);
        if (d > 16f) return;
        if (PlayerInside && !greeted)
        {
            greeted = true;
            GameHUD.Show(Loc.T("İçeride biri var... Bir yerden vuruyor.", "Someone is in here... Knocking from somewhere."), 4f);
        }
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = Random.Range(5f, 9f);
        StartCoroutine(Knock());
    }

    IEnumerator Knock()
    {
        for (int i = 0; i < 3; i++)
        {
            if (knockBox == null || knockBox.Opened) yield break;
            AudioManager.PlayAt("cekic", knockBox.transform.position + Vector3.up, 0.55f, 16f, Random.Range(0.45f, 0.55f));
            yield return new WaitForSeconds(0.38f);
        }
    }

    void Opened(Container c)
    {
        if (Solved) return;
        AudioManager.Play2D("cigilik", 0.45f, 0.7f);
        Player.Shake(0.4f, 0.07f);
        Solve();
        GameHUD.Show(Loc.T("Dolapta kimse yoktu... Sadece tahtanın içinde derin tırnak izleri. Vuruşlar sustu.",
                           "There was no one in the cupboard... Only deep scratch marks in the wood. The knocking stopped."), 5f);
    }
}
