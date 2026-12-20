using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CrearEscenaEnemigo
{
    [MenuItem("Tools/Crear Escena Enemigo")]
    public static void Crear()
    {
        // Suelo
        GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
        plane.name = "Plane";
        plane.transform.localScale = new Vector3(5f, 1f, 5f);

        // Puntos de patrulla (objetos vacios)
        GameObject a = new GameObject("A");
        a.transform.position = new Vector3(-6f, 1f, 4f);
        GameObject b = new GameObject("B");
        b.transform.position = new Vector3(6f, 1f, 4f);

        // Jugador
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "PlayerCharacter";
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, -6f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        player.AddComponent<CharacterController>();
        player.AddComponent<PlayerMovement>();

        // Enemigo
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Enemy";
        enemy.transform.position = a.transform.position;
        Enemy e = enemy.AddComponent<Enemy>();
        SerializedObject so = new SerializedObject(e);
        so.FindProperty("posA").objectReferenceValue = a.transform;
        so.FindProperty("posB").objectReferenceValue = b.transform;
        so.FindProperty("targetCharacter").objectReferenceValue = player.transform;
        so.ApplyModifiedPropertiesWithoutUndo();

        // Camara
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 18f, -16f);
            cam.transform.rotation = Quaternion.Euler(50f, 0f, 0f);
        }

        Selection.activeGameObject = enemy;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
    }
}
