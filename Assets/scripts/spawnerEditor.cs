using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(checkpointSystem))]
public class spawnerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        checkpointSystem spawner = (checkpointSystem)target;

        if (GUILayout.Button("Add Checkpoint"))
        {

                GameObject newObj = (GameObject)PrefabUtility.InstantiatePrefab(spawner.prefab);
                newObj.transform.position = spawner.transform.position;
                newObj.transform.SetParent(spawner.transform);

                spawner.checkpoints.Add(newObj);

                EditorUtility.SetDirty(spawner);

        }
    }
}
