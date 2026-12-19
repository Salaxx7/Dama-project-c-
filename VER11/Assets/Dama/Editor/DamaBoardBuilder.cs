using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Dama.EditorTools
{
    /// <summary>
    /// Menu Dama > Construire plateau et pions dans la scene.
    /// Cree de VRAIS objets dans la scene (64 cases + 24 pions) a partir de prefabs :
    /// on les modifie ensuite dans la Hierarchy / l'Inspector. Modifier un prefab
    /// (Assets/Dama/Prefabs) change toutes les cases ou tous les pions d'un coup.
    /// </summary>
    public static class DamaBoardBuilder
    {
        const string Dir = "Assets/Dama";
        const string MatDir = Dir + "/Materials";
        const string PrefabDir = Dir + "/Prefabs";

        [MenuItem("Dama/Construire plateau et pions dans la scene")]
        public static void BuildInScene()
        {
            var view = UnityEngine.Object.FindFirstObjectByType<BoardView>();
            if (view == null)
            {
                var go = new GameObject("DamaGame");
                Undo.RegisterCreatedObjectUndo(go, "Dama");
                view = go.AddComponent<BoardView>();
            }

            Material light = LoadMat("LightSquare", new Color(0.87f, 0.72f, 0.50f));
            Material dark = LoadMat("DarkSquare", new Color(0.43f, 0.27f, 0.16f));

            GameObject squarePrefab = MakePrefab("Square", MakeSquare);
            GameObject whitePrefab = MakePrefab("WhitePawn", () => MakePawn("WhitePawn", PlayerColor.White));
            GameObject blackPrefab = MakePrefab("BlackPawn", () => MakePawn("BlackPawn", PlayerColor.Black));

            if (view.boardRoot != null) Undo.DestroyObjectImmediate(view.boardRoot.gameObject);
            if (view.piecesRoot != null) Undo.DestroyObjectImmediate(view.piecesRoot.gameObject);

            var board = new GameObject("Board");
            var pieces = new GameObject("Pieces");
            Undo.RegisterCreatedObjectUndo(board, "Dama board");
            Undo.RegisterCreatedObjectUndo(pieces, "Dama pieces");

            // 64 cases
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    var sq = (GameObject)PrefabUtility.InstantiatePrefab(squarePrefab, board.transform);
                    sq.name = "Square " + (char)('a' + c) + (r + 1);
                    sq.transform.localPosition = new Vector3(c, 0f, r);
                    var rend = sq.GetComponent<Renderer>();
                    rend.sharedMaterial = (r + c) % 2 == 0 ? dark : light;
                    var sc = sq.GetComponent<SquareClick>();
                    sc.row = r; sc.col = c;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(sq.transform);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(rend);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(sc);
                }

            // 12 pions blancs (lignes 1-3) + 12 noirs (lignes 6-8), cases sombres
            int nw = 0, nb = 0;
            for (int pass = 0; pass < 2; pass++)
            {
                bool white = pass == 0;
                int[] rows = white ? new[] { 0, 1, 2 } : new[] { 7, 6, 5 };
                foreach (int r in rows)
                    for (int c = 0; c < 8; c++)
                    {
                        if ((r + c) % 2 != 0) continue;
                        var p = (GameObject)PrefabUtility.InstantiatePrefab(white ? whitePrefab : blackPrefab, pieces.transform);
                        p.name = (white ? "White Pawn " + (++nw) : "Black Pawn " + (++nb)).ToString();
                        p.transform.localPosition = new Vector3(c, 0.18f, r);
                        var pv = p.GetComponent<PieceView>();
                        pv.startRow = r; pv.startCol = c;
                        PrefabUtility.RecordPrefabInstancePropertyModifications(p.transform);
                        PrefabUtility.RecordPrefabInstancePropertyModifications(pv);
                    }
            }

            view.boardRoot = board.transform;
            view.piecesRoot = pieces.transform;
            EditorUtility.SetDirty(view);
            EditorSceneManager.MarkSceneDirty(view.gameObject.scene);
            Selection.activeGameObject = view.gameObject;

            EditorUtility.DisplayDialog("Dama",
                "Plateau (64 cases) et pions (24) crees dans la scene.\nSauvegarde la scene (Ctrl+S).", "OK");
        }

        // ---------------- prefabs ----------------
        static GameObject MakePrefab(string name, Func<GameObject> make)
        {
            string path = PrefabDir + "/" + name + ".prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            if (!AssetDatabase.IsValidFolder(PrefabDir)) AssetDatabase.CreateFolder(Dir, "Prefabs");
            var tmp = make();
            var prefab = PrefabUtility.SaveAsPrefabAsset(tmp, path);
            UnityEngine.Object.DestroyImmediate(tmp);
            return prefab;
        }

        static GameObject MakeSquare()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);   // garde son BoxCollider
            go.name = "Square";
            go.transform.localScale = new Vector3(1f, 0.2f, 1f);
            go.GetComponent<Renderer>().sharedMaterial = LoadMat("LightSquare", new Color(0.87f, 0.72f, 0.50f));
            go.AddComponent<SquareClick>();
            return go;
        }

        static GameObject MakePawn(string name, PlayerColor color)
        {
            var root = new GameObject(name);
            var pv = root.AddComponent<PieceView>();
            pv.color = color;

            var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            UnityEngine.Object.DestroyImmediate(disc.GetComponent<Collider>());   // le rayon doit toucher une case
            disc.name = "Disc";
            disc.transform.SetParent(root.transform, false);
            disc.transform.localScale = new Vector3(0.8f, 0.08f, 0.8f);
            disc.GetComponent<Renderer>().sharedMaterial = color == PlayerColor.White
                ? LoadMat("WhitePiece", new Color(0.90f, 0.66f, 0.36f))
                : LoadMat("BlackPiece", new Color(0.27f, 0.15f, 0.11f));

            var crown = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            UnityEngine.Object.DestroyImmediate(crown.GetComponent<Collider>());
            crown.name = "KingCrown";
            crown.transform.SetParent(root.transform, false);
            crown.transform.localPosition = new Vector3(0f, 0.13f, 0f);
            crown.transform.localScale = new Vector3(0.5f, 0.05f, 0.5f);
            crown.GetComponent<Renderer>().sharedMaterial = LoadMat("GoldCrown", new Color(0.95f, 0.75f, 0.20f));
            crown.SetActive(false);
            pv.kingCrown = crown;
            return root;
        }

        static Material LoadMat(string name, Color color)
        {
            string path = MatDir + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;

            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            m.color = color;
            if (!AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.CreateFolder(Dir, "Materials");
            AssetDatabase.CreateAsset(m, path);
            return m;
        }
    }
}
