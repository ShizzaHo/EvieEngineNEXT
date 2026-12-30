using UnityEngine;

namespace EvieShooterCore.Demo
{
    // Analytic two-link solution. Anchor the hand to the weapon, bend the elbow outward.
    [DefaultExecutionOrder(110)]
    public sealed class RangeArm : MonoBehaviour
    {
        private Transform cameraSpace, forearm, wrist, upper;
        private float side;

        internal void Bind(float sign, Transform sleeve, Transform cuff, Transform shoulder)
        {
            side = sign;
            forearm = sleeve;
            wrist = cuff;
            upper = shoulder;
            cameraSpace = transform.GetComponentInParent<HandsView>().transform;
        }

        private void LateUpdate()
        {
            var shoulder = cameraSpace.TransformPoint(new Vector3(side*.19f,-.21f,-.085f));
            var hand = transform.position;
            var axis = hand - shoulder;
            float distance = Mathf.Max(.001f,axis.magnitude);
            axis /= distance;
            var pole = cameraSpace.TransformDirection(new Vector3(side*.68f,-1,0));
            var bend = Vector3.ProjectOnPlane(pole,axis).normalized;
            const float length = .395f;
            float height = Mathf.Sqrt(Mathf.Max(0,length*length-.25f*distance*distance));
            var elbow = (shoulder+hand)*.5f + bend*height;
            Segment(upper,shoulder,elbow,.132f);
            Segment(forearm,elbow,hand,.106f);
            wrist.SetPositionAndRotation(Vector3.MoveTowards(hand,elbow,.067f),forearm.rotation);
        }

        static void Segment(Transform t,Vector3 a,Vector3 b,float width)
        {
            t.SetPositionAndRotation((a+b)*.5f,Quaternion.LookRotation(b-a));
            t.localScale = new Vector3(width,width,(b-a).magnitude+.025f);
        }
    }
}
