using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public static class AbsorbEnergyClipCreator
{
    // Configuracion de la animacion
    private const float ReachAngle = 75f;
    private const int FrameRate = 60;
    private const string NodePath = "Sketchfab_model/root/GLTF_SceneRootNode";
    private const string SavePath = "Assets/Animations/Player/AbsorbEnergy.anim";

    // Cada brazo: hombro, antebrazo y las dos piezas de la pinza
    private static readonly string[][] ArmParts =
    {
        new[] { "Cylinder.008_6", "Cylinder.006_5", "Cylinder.010_7", "Cylinder.011_8" },
        new[] { "Cylinder.017_13", "Cylinder.016_12", "Cylinder.019_14", "Cylinder.020_15" }
    };

    [MenuItem("Lightbound/Create Absorb Energy Animation")]
    public static void CreateClip()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || AnimationMode.InAnimationMode())
        {
            Debug.LogError("Exit Play mode and turn off Animation Preview/Record first.");
            return;
        }

        GameObject model = Selection.activeGameObject;
        if (model == null || model.GetComponent<Animator>() == null)
        {
            Debug.LogError("Select the robot model that contains the Animator.");
            return;
        }

        // Usar la pose original del modelo importado si esta disponible
        GameObject source = PrefabUtility.GetCorrespondingObjectFromSource(model);
        Transform root = source != null ? source.transform : model.transform;
        Transform partsRoot = root.Find(NodePath);

        if (partsRoot == null || model.transform.Find(NodePath) == null)
        {
            Debug.LogError("Robot hierarchy not found. Select toy_robot_animated, not VisualRobot.");
            return;
        }

        // Averiguar hacia donde mira el robot mediante sus ojos
        Transform head = partsRoot.Find("Cylinder.002_2");
        Transform eyes = partsRoot.Find("Cylinder.002_2/Object_9");
        MeshFilter eyeMesh = eyes != null ? eyes.GetComponent<MeshFilter>() : null;
        if (head == null || eyeMesh == null || eyeMesh.sharedMesh == null)
        {
            Debug.LogError("The original head/eye meshes were not found.");
            return;
        }

        Vector3 eyeCenter = partsRoot.InverseTransformPoint(
            eyes.TransformPoint(eyeMesh.sharedMesh.bounds.center));
        Vector3 forward = Vector3.ProjectOnPlane(eyeCenter - head.localPosition, Vector3.up);
        if (forward.sqrMagnitude < 0.0001f)
        {
            Debug.LogError("Could not determine robot forward direction.");
            return;
        }
        // El modelo tiene los ojos en el eje Z, con el signo segun la importacion
        forward = forward.z >= 0f ? Vector3.forward : Vector3.back;
        Vector3 axis = Vector3.Cross(Vector3.down, forward).normalized;

        AnimationClip clip = new AnimationClip();
        clip.name = "AbsorbEnergy";
        clip.frameRate = FrameRate;
        var bindings = new List<EditorCurveBinding>();
        var curves = new List<AnimationCurve>();

        foreach (string[] arm in ArmParts)
        {
            Transform shoulder = partsRoot.Find(arm[0]);
            if (shoulder == null)
            {
                Debug.LogError("Missing shoulder: " + arm[0]);
                Object.DestroyImmediate(clip);
                return;
            }

            foreach (string partName in arm)
            {
                Transform part = partsRoot.Find(partName);
                if (part == null || model.transform.Find(NodePath + "/" + partName) == null)
                {
                    Debug.LogError("Missing arm part: " + partName);
                    Object.DestroyImmediate(clip);
                    return;
                }

                // Todas las piezas giran juntas alrededor del hombro
                AddPartCurves(part, shoulder.localPosition, axis, root, bindings, curves);
            }
        }

        AnimationUtility.SetEditorCurves(clip, bindings.ToArray(), curves.ToArray());
        clip.EnsureQuaternionContinuity();
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = false;
        settings.loopBlend = false;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
        {
            AssetDatabase.CreateFolder("Assets", "Animations");
        }
        if (!AssetDatabase.IsValidFolder("Assets/Animations/Player"))
        {
            AssetDatabase.CreateFolder("Assets/Animations", "Player");
        }

        // No sobrescribir animaciones que ya existan
        string path = AssetDatabase.GenerateUniqueAssetPath(SavePath);
        AssetDatabase.CreateAsset(clip, path);
        AssetDatabase.SaveAssets();
        Selection.activeObject = clip;
        EditorGUIUtility.PingObject(clip);
        Debug.Log("Absorb energy animation created: " + path);
    }

    private static void AddPartCurves(Transform part, Vector3 pivot, Vector3 axis,
        Transform root, List<EditorCurveBinding> bindings, List<AnimationCurve> curves)
    {
        string path = AnimationUtility.CalculateTransformPath(part, root);
        string[] properties = { "m_LocalPosition.x", "m_LocalPosition.y", "m_LocalPosition.z",
            "m_LocalRotation.x", "m_LocalRotation.y", "m_LocalRotation.z", "m_LocalRotation.w" };
        var channels = new AnimationCurve[properties.Length];
        for (int i = 0; i < channels.Length; i++)
        {
            channels[i] = new AnimationCurve();
        }

        Vector3 restPosition = part.localPosition;
        Quaternion restRotation = part.localRotation;

        // 0-0.3 s: levantar; 0.3-0.5 s: mantener; 0.5-0.8 s: bajar
        for (int frame = 0; frame <= 48; frame++)
        {
            float amount;
            if (frame <= 18)
            {
                amount = Mathf.SmoothStep(0f, 1f, frame / 18f);
            }
            else if (frame <= 30)
            {
                amount = 1f;
            }
            else
            {
                amount = Mathf.SmoothStep(1f, 0f, (frame - 30) / 18f);
            }

            Quaternion turn = Quaternion.AngleAxis(ReachAngle * amount, axis);
            Vector3 position = pivot + turn * (restPosition - pivot);
            Quaternion rotation = turn * restRotation;
            float[] values = { position.x, position.y, position.z,
                rotation.x, rotation.y, rotation.z, rotation.w };

            for (int i = 0; i < channels.Length; i++)
            {
                channels[i].AddKey(frame / (float)FrameRate, values[i]);
            }
        }

        for (int i = 0; i < channels.Length; i++)
        {
            bindings.Add(EditorCurveBinding.FloatCurve(path, typeof(Transform), properties[i]));
            curves.Add(channels[i]);
        }
    }
}
