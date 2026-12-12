using UnityEngine;

/// <summary>Basit şekillerden (küp, silindir, küre...) model kurmak için yardımcılar.</summary>
public static class Shapes
{
    /// <summary>Bir parça ekler. Varsayılan olarak çarpışma kutusunu kaldırır.</summary>
    public static GameObject Part(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 localScale,
                                  Vector3 localEuler, Material mat, bool keepCollider = false, string name = null)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name ?? type.ToString();
        if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(localEuler);
        go.transform.localScale = localScale;
        if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    public static GameObject Box(Transform parent, Vector3 pos, Vector3 scale, Material mat, Vector3 euler = default, bool collider = false, string name = null)
        => Part(parent, PrimitiveType.Cube, pos, scale, euler, mat, collider, name);

    /// <summary>Silindir: scale.y = toplam yükseklik (Unity silindiri 2 birim boyunda olduğu için yarıya bölünür).</summary>
    public static GameObject Cyl(Transform parent, Vector3 pos, float diameter, float height, Material mat, Vector3 euler = default, bool collider = false, string name = null)
        => Part(parent, PrimitiveType.Cylinder, pos, new Vector3(diameter, height * 0.5f, diameter), euler, mat, collider, name);

    public static GameObject Ball(Transform parent, Vector3 pos, Vector3 scale, Material mat, Vector3 euler = default, bool collider = false, string name = null)
        => Part(parent, PrimitiveType.Sphere, pos, scale, euler, mat, collider, name);

    public static GameObject Capsule(Transform parent, Vector3 pos, Vector3 scale, Material mat, Vector3 euler = default, bool collider = false, string name = null)
        => Part(parent, PrimitiveType.Capsule, pos, scale, euler, mat, collider, name);

    public static Transform Group(Transform parent, string name, Vector3 localPos, float rotY = 0f)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = localPos;
        t.localRotation = Quaternion.Euler(0f, rotY, 0f);
        return t;
    }

    public static Light PointLight(Transform parent, Vector3 localPos, Color color, float range, float intensity, bool shadows = false)
    {
        var l = new GameObject("Işık").AddComponent<Light>();
        l.transform.SetParent(parent, false);
        l.transform.localPosition = localPos;
        l.type = LightType.Point;
        l.color = color;
        l.range = range;
        l.intensity = intensity;
        l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        return l;
    }

    /// <summary>Arazinin o noktadaki yüksekliği (arazi yoksa 0).</summary>
    public static float GroundY(Vector3 p)
    {
        var t = Terrain.activeTerrain;
        return t != null ? t.SampleHeight(p) + t.transform.position.y : 0f;
    }

    public static Vector3 OnGround(Vector3 p) => new Vector3(p.x, GroundY(p), p.z);
}
