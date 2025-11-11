using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationClipOverrides : List<KeyValuePair<AnimationClip, AnimationClip>>
{
    public AnimationClipOverrides(int capacity) : base(capacity) {}

    public AnimationClip this[string name]
    {
        get { return this.Find(x => x.Key.name.Equals(name)).Value; }
        set
        {
            int index = this.FindIndex(x => x.Key.name.Equals(name));
            if (index != -1)
                this[index] = new KeyValuePair<AnimationClip, AnimationClip>(this[index].Key, value);
        }
    }
}
[Serializable]
public class AnimationGroup
{
    public string name;
    public List<string> animationNames;
    public List<AnimationClip> animationClips;
}
public class AnimationHandler : MonoBehaviour
{
    public Animator anim;
    protected AnimatorOverrideController animatorOverrideController;
    protected AnimationClipOverrides clipOverrides;
    public Player player;
    public float speedModifier = 1f;
    private void Start()
    {
        anim = GetComponent<Animator>();
        animatorOverrideController = new AnimatorOverrideController(anim.runtimeAnimatorController);
        anim.runtimeAnimatorController = animatorOverrideController;

        clipOverrides = new AnimationClipOverrides(animatorOverrideController.overridesCount);
        animatorOverrideController.GetOverrides(clipOverrides);
    }
    public void RebindAnimationSet(AnimationGroup overrideGroup)
    {
        for(int i = 0;i < overrideGroup.animationNames.Count; i++)
        {
            clipOverrides[overrideGroup.animationNames[i]] = overrideGroup.animationClips[i];
        }
        animatorOverrideController.ApplyOverrides(clipOverrides);
    }
    void OnAnimatorMove()
    {
        Vector3 deltaPosition = anim.deltaPosition;
        // 可以在这里调整移动速度
        deltaPosition *= speedModifier;
        // 如果使用 CharacterController，使用 Move 方法
        if (player != null)
        {
            player.AddTranslation(deltaPosition);
        }
        // 如果需要应用根运动的旋转
        transform.rotation *= anim.deltaRotation;
    }

    // AnimEvents 用于手动关键帧事件添加
    private void EnableWeaponCollider()
    {
        SystemManager.Instance.weaponManager.EnableWeaponCollider();
    }
    private void DisableWeaponCollider()
    {
        SystemManager.Instance.weaponManager.DisableCollider();
    }
}
