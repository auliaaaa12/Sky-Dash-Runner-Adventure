using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class soalmanager : MonoBehaviour
{
    public AudioSource benar_audio, salah_audio;
    [Header("UI Text")]
    public TMP_Text skor_T;
    public TMP_Text terjawab_T;

    [Header("Warna Tombol")]
    public Color warnatombolbenar;
    public Color warnatombolsalah;

    [Header("Kunci Jawaban")]
    public string[] kuncijawaban;
    public int nomor()
    {
        for (int i = 0; i < transform.childCount; i++){
            if (transform.GetChild(i).gameObject.activeSelf){
                return i;
            }
        }
        return -1;
    }

    public int skor = 0;
    public int soalterjawab = 0;
    

    // ================================
    // DIPANGGIL SAAT TOMBOL DIKLIK
    // ================================
    public void jawab(GameObject tombol)
    {
        // Matikan semua tombol jawaban
        for (int i = 0; i < tombol.transform.parent.childCount; i++)
        {
            tombol.transform.parent
                .GetChild(i)
                .GetComponent<Button>()
                .interactable = false;
        }

        // Cek jawaban
        if (tombol.name == kuncijawaban[nomor()]){
            benar_audio.Play();
            tombol.GetComponent<Image>().color = warnatombolbenar;
            skor += 20; // ✅ TAMBAH SKOR
        }else{
            salah_audio.Play();
            tombol.GetComponent<Image>().color = warnatombolsalah;
        }

        soalterjawab++;
        StartCoroutine(TutupSoal());
    }

    // ================================
    // TUTUP SOAL SETELAH DELAY
    // ================================
    IEnumerator TutupSoal()
    {
        yield return new WaitForSecondsRealtime(1.5f);

        transform.GetChild(nomor()).gameObject.SetActive(false);

        Time.timeScale = 1f; // LANJUTKAN GAME

        FindObjectOfType<Player>().isground = true;
    }

    // ================================
    // UPDATE UI (WAJIB DI LUAR!)
    // ================================
    void Update()
    {
        skor_T.text = "Skor : " + skor;
        terjawab_T.text = "Soal : " + soalterjawab + "/5";
    }
}

