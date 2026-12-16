using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Bu kontrol oyunu calistirmaz; gercek can mantigini ve ses aktarimini denetler.
public static class AssignmentChecks
{
    [MenuItem("Tools/DENEK-04/Can ve Ses Kontrolu")]
    private static void RunChecks()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("DENEK-04 kontrolü",
                "Önce Play modunu durdur, sonra bu kontrolü yeniden çalıştır.", "Tamam");
            return;
        }

        int passed = 0;
        var failures = new List<string>();

        try
        {
            var lives = new PlayerLives(3, 1.5d);
            Check(lives.CurrentLives == 3 && lives.MaxLives == 3 && !lives.IsDead,
                "Yeni oyun 3 canla başlamalı.", ref passed, failures);
            Check(lives.TryTakeDamage(10d) && lives.CurrentLives == 2,
                "İlk hasar canı 2'ye indirmeli.", ref passed, failures);
            Check(!lives.TryTakeDamage(10d) && lives.CurrentLives == 2,
                "Aynı andaki ikinci temas can götürmemeli.", ref passed, failures);
            Check(!lives.TryTakeDamage(11.49d) && lives.CurrentLives == 2,
                "Koruma süresindeki temas can götürmemeli.", ref passed, failures);
            Check(lives.TryTakeDamage(11.5d) && lives.CurrentLives == 1,
                "Koruma bittiğinde ikinci hasar canı 1'e indirmeli.", ref passed, failures);
            Check(lives.TryTakeDamage(13d) && lives.CurrentLives == 0 && lives.IsDead,
                "Üçüncü geçerli hasar canı bitirmeli.", ref passed, failures);
            Check(!lives.TryTakeDamage(20d) && lives.CurrentLives == 0,
                "Can bittiğinde yeni hasar kabul edilmemeli.", ref passed, failures);

            lives.Reset();
            Check(lives.CurrentLives == 3 && !lives.IsDead && !lives.IsProtected(0d),
                "Yeniden başlatma 3 canı geri getirmeli ve korumayı temizlemeli.", ref passed, failures);
            Check(lives.TryTakeDamage(0d) && lives.CurrentLives == 2,
                "Yeniden başlatınca önceki oyunun hasar zamanı taşınmamalı.", ref passed, failures);

            string[] clipNames = { "Jump", "Coin", "Hit", "GameOver", "Click" };
            foreach (string clipName in clipNames)
            {
                AudioClip clip = Resources.Load<AudioClip>("GameAudio/" + clipName);
                Check(clip != null && clip.length > 0f,
                    "Ses içe aktarılmalı: " + clipName, ref passed, failures);
            }

            Check(AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Main Menü.unity") != null,
                "Ana menü sahnesi bulunmalı.", ref passed, failures);
            Check(AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/SampleScene.unity") != null,
                "Oyun sahnesi bulunmalı.", ref passed, failures);
        }
        catch (Exception exception)
        {
            failures.Add("Kontrol sırasında beklenmeyen hata: " + exception.Message);
            Debug.LogException(exception);
        }

        string result = "Başarılı: " + passed + " | Başarısız: " + failures.Count;
        string scope = "Bu kontrol can mantığı, ses içe aktarımı ve sahne dosyalarını denetler. " +
            "Çarpışma, sesin duyulması ve ekran görünümü için oyunu ayrıca Play modunda dene.";

        if (failures.Count == 0)
            Debug.Log("DENEK-04 kontrolü — " + result + "\n" + scope);
        else
            Debug.LogError("DENEK-04 kontrolü — " + result + "\n" + string.Join("\n", failures) + "\n" + scope);

        EditorUtility.DisplayDialog("DENEK-04 can ve ses kontrolü",
            result + "\n\n" + (failures.Count > 0 ? string.Join("\n", failures) + "\n\n" : "") + scope,
            "Tamam");
    }

    private static void Check(bool condition, string failureMessage, ref int passed, List<string> failures)
    {
        if (condition)
            passed++;
        else
            failures.Add(failureMessage);
    }
}
