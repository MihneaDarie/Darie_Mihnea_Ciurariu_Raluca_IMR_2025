using UnityEngine;

public class Target : MonoBehaviour
{
    [Header("References")]
    public ScoreManager scoreManager;

    [Header("Settings")]
    public bool debugLog = true; 
    public ParticleSystem hitEffect;

    private void OnTriggerEnter(Collider other)
    {
        ThrowableCapture thrown = other.GetComponent<ThrowableCapture>();
        if (thrown != null)
        {
            if (thrown.HasBeenReleased)
            {
                float distance = Vector3.Distance(thrown.ReleasePosition, transform.position);
                float velocity = thrown.ReleaseVelocity.magnitude;
                int points = Mathf.RoundToInt(distance * velocity);

                if (scoreManager != null)
                    scoreManager.AddScore(points);

                if (hitEffect != null)
                {
                    Instantiate(hitEffect, transform.position, Quaternion.identity);
                }


                Debug.Log($"Hit after release! Distance: {distance:F2}, Velocity: {velocity:F2}, Points: {points}");
            }
            else
            {
                Debug.Log("Ignored hit — object still being held");
            }
        }
    }

}
