using System;
using System.Collections.Generic;
using UnrealEngine;

public class RotateBonesToTargetManager : IClear
{
	private long HandleCount;

	private readonly CharacterSkillComponent? SkillComp;

	private readonly CharacterAiComponent? AiComp;

	private readonly DoublyLinkedList<RotateBonesParams> Params = new DoublyLinkedList<RotateBonesParams>((RotateBonesParams)null);

	private readonly DoublyLinkedList<RotateBonesParams> PauseParams = new DoublyLinkedList<RotateBonesParams>((RotateBonesParams)null);

	private readonly Dictionary<string, float> CurrentAlphaMap = new Dictionary<string, float>();

	private readonly Dictionary<string, float> PauseAlphaMap = new Dictionary<string, float>();

	private readonly Vector CurrentTargetOffset = Vector.Create();

	private bool InTargetLerp;

	private readonly Vector DefaultTargetOffset = Vector.Create();

	private float LerpSpeed = 100f;

	private float TargetUpdateThresholdSquared = 100f;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpTargetOffset = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Transform TmpTransform = Transform.Create();

	public CharacterActorComponent ActorComp { get; private set; }

	public RotateBonesToTargetManager(CharacterActorComponent actorComp)
	{
		ActorComp = actorComp;
		SkillComp = ((EntityComponent)ActorComp).Entity.GetComponent<CharacterSkillComponent>();
		AiComp = ((EntityComponent)ActorComp).Entity.GetComponent<CharacterAiComponent>();
	}

	public bool ClearObject()
	{
		Params.RemoveAllNodeWithoutHead();
		PauseParams.RemoveAllNodeWithoutHead();
		CurrentAlphaMap.Clear();
		PauseAlphaMap.Clear();
		DefaultTargetOffset.Reset();
		return true;
	}

	public void SetDefaultTarget(FVector defaultTargetOffset, float lerpSpeed, float targetUpdateThreshold)
	{
		DefaultTargetOffset.FromUeVector(ref defaultTargetOffset);
		LerpSpeed = lerpSpeed;
		TargetUpdateThresholdSquared = targetUpdateThreshold * targetUpdateThreshold;
		if (Params.GetHeadNode() == Params.GetTailNode())
		{
			GetCurrentTargetOffset(CurrentTargetOffset);
			InTargetLerp = false;
		}
	}

	public long SetBoneToTarget(TArray<string> boneNames, float timeLength)
	{
		RotateBonesParams rotateBonesParams = new RotateBonesParams(++HandleCount, boneNames);
		rotateBonesParams.Set(timeLength, 1f, CurrentAlphaMap);
		Params.AddTail(rotateBonesParams);
		return rotateBonesParams.Handle;
	}

	public void StopBoneToTarget(long handle, float timeLength)
	{
		DoublyLinkedNode<RotateBonesParams> headNode = Params.GetHeadNode();
		DoublyLinkedNode<RotateBonesParams> val = headNode?.Next;
		while (val != null && val != headNode)
		{
			RotateBonesParams element = val.Element;
			if (element != null && element.Handle == handle)
			{
				val.Element.Set(timeLength, 0f, CurrentAlphaMap);
				break;
			}
			val = val.Next;
		}
	}

	public long PauseByNames(TArray<string> boneNames, float startLerpTime)
	{
		RotateBonesParams rotateBonesParams = new RotateBonesParams(++HandleCount, boneNames);
		rotateBonesParams.Set(startLerpTime, 1f, PauseAlphaMap);
		PauseParams.AddTail(rotateBonesParams);
		return rotateBonesParams.Handle;
	}

	public void ClearPause(long handle, float endLerpTime)
	{
		DoublyLinkedNode<RotateBonesParams> headNode = PauseParams.GetHeadNode();
		DoublyLinkedNode<RotateBonesParams> val = headNode?.Next;
		while (val != null && val != headNode)
		{
			RotateBonesParams element = val.Element;
			if (element != null && element.Handle == handle)
			{
				val.Element.Set(endLerpTime, 0f, PauseAlphaMap);
				break;
			}
			val = val.Next;
		}
	}

	public void Update(float deltaSeconds)
	{
		DoublyLinkedNode<RotateBonesParams> val = Params.GetTailNode();
		DoublyLinkedNode<RotateBonesParams> headNode = Params.GetHeadNode();
		CurrentAlphaMap.Clear();
		if (val == headNode)
		{
			return;
		}
		while (val != null && val != headNode)
		{
			val.Element?.GetAndUpdate(deltaSeconds, CurrentAlphaMap);
			RotateBonesParams element = val.Element;
			if (element != null && element.IsEnd())
			{
				Params.RemoveThis(val);
			}
			val = val.Pre;
		}
		DoublyLinkedNode<RotateBonesParams> val2 = PauseParams.GetTailNode();
		DoublyLinkedNode<RotateBonesParams> headNode2 = PauseParams.GetHeadNode();
		PauseAlphaMap.Clear();
		while (val2 != null && val2 != headNode2)
		{
			val2.Element?.GetAndUpdate(deltaSeconds, PauseAlphaMap);
			RotateBonesParams element2 = val2.Element;
			if (element2 != null && element2.IsEnd())
			{
				PauseParams.RemoveThis(val2);
			}
			val2 = val2.Pre;
		}
		GetCurrentTargetOffset(TmpTargetOffset);
		double num = Vector.DistSquared(TmpTargetOffset, CurrentTargetOffset);
		if (InTargetLerp)
		{
			if (num <= 100.0)
			{
				InTargetLerp = false;
			}
		}
		else if (num > (double)TargetUpdateThresholdSquared)
		{
			InTargetLerp = true;
		}
		if (InTargetLerp)
		{
			float num2 = (float)Math.Sqrt(num);
			float num3 = deltaSeconds * LerpSpeed;
			if (num3 > num2)
			{
				CurrentTargetOffset.DeepCopy(TmpTargetOffset);
				return;
			}
			TmpVector.DeepCopy(CurrentTargetOffset);
			Vector.Lerp(TmpVector, TmpTargetOffset, (double)(num3 / num2), CurrentTargetOffset);
		}
	}

	public void GetActivateBones(TMap<string, float> outMap)
	{
		outMap.Empty(0);
		foreach (KeyValuePair<string, float> item in CurrentAlphaMap)
		{
			float num = item.Value;
			if (PauseAlphaMap.TryGetValue(item.Key, out var value))
			{
				num *= 1f - value;
			}
			if (num != 0f)
			{
				outMap.Add(item.Key, num);
			}
		}
	}

	public void GetTargetOffset(ref FVector outVector)
	{
		outVector.Set((float)CurrentTargetOffset.X, (float)CurrentTargetOffset.Y, (float)CurrentTargetOffset.Z);
	}

	private void GetCurrentTargetOffset(Vector @out)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		FTransformDouble val;
		if (SkillComp != null && SkillComp.SkillTarget != null)
		{
			Vector tmpVector = TmpVector;
			val = SkillComp.GetTargetTransform();
			FVectorDouble location = val.GetLocation();
			tmpVector.FromUeVector(ref location);
			flag = true;
		}
		if (!flag && AiComp != null)
		{
			EntityHandle? currentTarget = AiComp.AiController.AiHateList.GetCurrentTarget();
			object obj;
			if (currentTarget == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = currentTarget.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			}
			BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
			if (baseActorComponent != null)
			{
				TmpVector.DeepCopy(baseActorComponent.ActorLocationProxy);
				flag = true;
			}
		}
		if (flag)
		{
			Transform tmpTransform = TmpTransform;
			val = ((USceneComponent)((ACharacter)ActorComp.Actor).Mesh).D_K2_GetComponentToWorld();
			tmpTransform.FromUeTransform(ref val);
			TmpTransform.InverseTransformPosition(TmpVector, @out);
		}
		else
		{
			@out.DeepCopy(DefaultTargetOffset);
		}
	}
}
