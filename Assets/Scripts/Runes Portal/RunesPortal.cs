using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RunesPortal : MonoBehaviour
{
    public static event Action<BountySO> OnPlayerEnterPortal;
    private BountySO selectedBounty;

    private void OnEnable()
    {
        BountyBoardUI.OnPlayerChooseBounty += PlayerChooseBounty;
        PlayerInteraction.OnPlayerInteractWithPortal += PlayerEnterPortal;
    }
    private void OnDisable()
    {
        BountyBoardUI.OnPlayerChooseBounty -= PlayerChooseBounty;
        PlayerInteraction.OnPlayerInteractWithPortal -= PlayerEnterPortal;
    }

    private void PlayerChooseBounty(BountySO bounty)
    {
        selectedBounty = bounty;
    }

    private void PlayerEnterPortal()
    {
        if(selectedBounty == null) return;
        OnPlayerEnterPortal?.Invoke(selectedBounty);
    }
}
