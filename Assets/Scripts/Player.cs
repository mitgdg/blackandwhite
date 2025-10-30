using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{
    // public Bullet foodBulletPrefab;
    // public GameObject bulletContainer;

    // public void Teleport()
    // {
    //     Vector3 currentPosition = transform.position;
    //     float sign = Mathf.Sign(currentPosition.x);
    //     transform.position = new Vector3(-sign * (Mathf.Abs(currentPosition.x) - 1.5f), currentPosition.y, currentPosition.z);
    // }

    // public void LaunchBullet()
    // {
    //     Bullet bullet = Instantiate(foodBulletPrefab, transform.position, Quaternion.identity, bulletContainer.transform);
    //     StartCoroutine(DestroyBullet(bullet));
    // }

    // IEnumerator DestroyBullet(Bullet bullet)
    // {
    //     if (bullet != null)
    //     {
    //         yield return new WaitForSeconds(1);
    //         bullet.Destroy();
    //     }
    // }
}
