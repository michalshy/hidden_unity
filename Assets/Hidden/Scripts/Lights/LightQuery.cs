using UnityEngine;

public static class LightQuery
{
    public static float At(Vector3 point, LayerMask occluders)
    {
        float sum = 0;
        foreach (var l in  GameplayLight.All)
        {
            var distance = (l.transform.position - point).magnitude;
            if (distance > l.Radius)
            {
                continue;
            }
         
            if (Physics.Linecast(l.transform.position, point, occluders))
            {
                continue;
            }

            sum += (1f - distance / l.Radius) * l.Intensity;

        }
        return Mathf.Clamp(sum, 0f, 1.0f);
    }
}
