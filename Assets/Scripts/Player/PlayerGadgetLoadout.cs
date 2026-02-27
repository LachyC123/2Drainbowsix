using Breachline.Gadgets;
using UnityEngine;

namespace Breachline.Player
{
    public class PlayerGadgetLoadout : MonoBehaviour
    {
        [SerializeField] private GadgetBase primaryGadget;
        [SerializeField] private GadgetBase secondaryGadget;

        private void Update()
        {
            var controller = GetComponent<PlayerController>();
            if (controller == null || !controller.IsOwner) return;

            if (Input.GetKeyDown(KeyCode.G)) primaryGadget?.TryUse();
            if (Input.GetKeyDown(KeyCode.T)) secondaryGadget?.TryUse();
        }
    }
}
