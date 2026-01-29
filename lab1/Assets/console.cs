using UnityEngine;

public class console : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
            Debug.Log("Этот объект называется:" + gameObject.name);

        Rigidbody rb = GetComponent<Rigidbody>();
            if (rb!=null)
            {
                Debug.Log("Вес объекта" + rb.mass);
            }
            else
            {
            Debug.Log("Объект не имеет веса");
            }
    }


}
