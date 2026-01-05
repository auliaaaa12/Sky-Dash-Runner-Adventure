using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float jumpscale = 10f;

    Rigidbody2D body;
    SpriteRenderer sprite;
    Animator animator;
    public bool isground, iswall;
    // bool isDead = false;
    public soalmanager soalManager;
    public GameObject[] soal, gameover, finish;
    public AudioSource jump_audio, soal_audio, walk_audio, fall_audio, finish_audio;
    bool isFalling = false;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // if (isDead) return; // ❌ tidak dipakai dulu
        if (isFalling) return;
        if (Input.GetKey(KeyCode.RightArrow) && !iswall)
            runright();

        if (Input.GetKey(KeyCode.LeftArrow) && !iswall)
            runleft();

        if (Input.GetKeyUp(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.LeftArrow))
            stop();

        if (Input.GetKeyDown(KeyCode.UpArrow) && isground)
            jump();

        UpdateAnimation();

    }

    // =======================
    // CEK SOAL AKTIF
    // =======================
    int soalaktif()
    {
        if (soalManager == null) return -1;
        return soalManager.nomor(); // -1 jika tidak ada soal
    }

    // =======================
    // GERAK
    // =======================
    public void runright(){
        if (soalaktif() != -1 && !gameover[0].activeSelf && !finish[0].activeSelf) return;
        body.linearVelocity = new Vector2(speed, body.linearVelocity.y);
        sprite.flipX = false;

        if (isground && !walk_audio.isPlaying)
            walk_audio.Play();
    }

    public void runleft()
    {
        if (soalaktif() != -1 && !gameover[0].activeSelf && !finish[0].activeSelf) return;

        body.linearVelocity = new Vector2(-speed, body.linearVelocity.y);
        sprite.flipX = true;

        if (isground && !walk_audio.isPlaying)
            walk_audio.Play();
    }

    public void stop()
    {
        body.linearVelocity = new Vector2(0, body.linearVelocity.y);

        if (walk_audio.isPlaying)
            walk_audio.Stop();
    }

    public void jump()
    {
        if (soalaktif() != -1 || gameover[0].activeSelf || finish[0].activeSelf) return;

        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpscale);
        isground = false;

        if (jump_audio != null)
            jump_audio.Play();
    }

    // =======================
    // ANIMASI
    // =======================
    void UpdateAnimation()
    {
        if (body.linearVelocity.y > 0.1f)
        {
            animator.SetInteger("State", 2); // jump
            walk_audio.Stop();
        }
        else if (body.linearVelocity.y < -0.1f)
        {
            animator.SetInteger("State", 3); // fall
            walk_audio.Stop();
        }
        else if (Mathf.Abs(body.linearVelocity.x) > 0.1f && isground)
        {
            animator.SetInteger("State", 1); // run
        }
        else
        {
            animator.SetInteger("State", 0); // idle
        }
    }

    // =======================
    // GROUND CHECK (INI KUNCI LOMPAT)
    // =======================
    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            isground = true;
        }
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            isground = false;
        }
    }

    // =======================
    // TRIGGER
    // =======================
    bool water = false;
    void OnTriggerEnter2D(Collider2D obj)
    {
        Debug.Log("Collided with: " + obj.name);

        // 🔕 MATI KENA AIR (DIKOMEN DULU SESUAI PERMINTAAN)
        if (obj.CompareTag("Water") && !isFalling && !water)
        {
            isFalling = true;
            water = true;

            if (Camera.main != null)
                Camera.main.transform.parent = null; // Lepas kamera dari player
            body.linearVelocity = new Vector2(0, -1.2f);
            body.gravityScale = 1f;
            
            animator.SetInteger("State", 3); // falling into water

            if (walk_audio && walk_audio.isPlaying)
                walk_audio.Stop();

            if (fall_audio != null && fall_audio.clip != null){
                fall_audio.Play();
                }

            // Tampilkan game over setelah animasi jatuh selesai
            StartCoroutine(ShowGameOver()); // Sesuaikan delay dengan durasi animasi
        }
        if (obj.CompareTag("pos"))
        {
            if (soal_audio != null)
                soal_audio.Play();

            possoal p = obj.GetComponent<possoal>();

            if (p != null && p.index >= 0 && p.index < soal.Length)
            {
                soal[p.index].SetActive(true);
                Time.timeScale = 0f;

                obj.GetComponent<Collider2D>().enabled = false;
            }
        }
        if( obj.CompareTag("Finish")){
            if (soalManager != null && soalManager.soalterjawab == 5){
                finish[0].SetActive(true);
                finish_audio.Play();
            }
        }
    }
    IEnumerator ShowGameOver()
{
    yield return new WaitForSecondsRealtime(1.5f);

    body.linearVelocity = Vector2.zero;
    body.gravityScale = 0f;

    if (gameover != null && gameover.Length > 0)
    {
        gameover[0].SetActive(true);
    }
}

    // // =======================
    // // MATI (TIDAK DIPAKAI DULU)
    // // =======================
    // void Die()
    // {
    //     isDead = true;

    //     body.linearVelocity = Vector2.zero;
    //     body.gravityScale = 0f;

    //     animator.SetInteger("State", 3);

    //     Invoke(nameof(RestartGame), 1.2f);
    // }

    // void RestartGame()
    // {
    //     Time.timeScale = 1f;
    //     SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    // }
}