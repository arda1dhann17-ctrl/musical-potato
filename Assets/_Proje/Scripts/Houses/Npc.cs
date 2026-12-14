using UnityEngine;

/// <summary>Kurtarılan köylü: meydanda durur, konuşunca sırayla bir şeyler anlatır.</summary>
public class Npc : MonoBehaviour, IInteractable
{
    public string nameTr, nameEn;
    public string[] linesTr = new string[0], linesEn = new string[0];
    int next;

    public string Prompt => Loc.T($"[E] {nameTr} ile konuş", $"[E] Talk to {nameEn}");

    public void Interact(PlayerController player)
    {
        var lines = Loc.En ? linesEn : linesTr;
        if (lines.Length == 0) return;
        GameHUD.Show(Loc.T(nameTr, nameEn) + ": " + lines[next % lines.Length], 6f);
        next++;
    }

    void Update()
    {
        var p = GameFlow.Instance != null ? GameFlow.Instance.player : null;
        if (p == null) return;
        var d = p.transform.position - transform.position;
        d.y = 0f;
        if (d.sqrMagnitude > 64f || d.sqrMagnitude < 0.01f) return;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), Time.deltaTime * 2.5f);
    }
}
