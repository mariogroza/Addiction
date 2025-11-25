using UnityEngine;

namespace DarkDeepDemo
{
    public class InkBall : MonoBehaviour
    {
        public AudioSource splashSound;

        private void Start()
        {
            splashSound = GetComponentInChildren<AudioSource>();
        }

        private void OnCollisionEnter2D(Collision2D o)
        {
            
            GameObject soundPlayer = new GameObject("TempSound");
            soundPlayer.transform.position = this.transform.position;

            AudioSource tempAudioSource = soundPlayer.AddComponent<AudioSource>();

            
            tempAudioSource.clip = splashSound.clip; 
            tempAudioSource.pitch = Random.Range(.4f, .6f);

            tempAudioSource.Play();

            float soundDuration = tempAudioSource.clip.length;
            Destroy(soundPlayer, soundDuration + 0.1f);


            GameObject splat = Instantiate(Player.Instance.splatter, this.transform.position, Quaternion.Euler(0, 0, Random.Range(0, 360)));
            Instantiate(Player.Instance.blueEx, this.transform.position, Quaternion.identity);

            Destroy(this.gameObject);
        }


    }

}
