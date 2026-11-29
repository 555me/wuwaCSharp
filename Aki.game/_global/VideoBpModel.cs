using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Sequence.Seq_BP.BPSeqDissolve;
using CSharpScript.Game;
using UnrealEngine;

[Model(0)]
public class VideoBpModel : ModelBase
{
	private readonly Dictionary<string, UMediaSource> VideoPreloadMap = new Dictionary<string, UMediaSource>();

	private BP_MediaDissolveManagea_C? VideoBpInternal;

	private static VideoBpModel? _Instance;

	public BP_MediaDissolveManagea_C? VideoBp => VideoBpInternal;

	public static VideoBpModel Instance => _Instance;

	public void AddToPreloadMap(string name, UMediaSource source)
	{
		VideoPreloadMap[name] = source;
	}

	public UMediaSource? GetFromPreloadMap(string name)
	{
		if (VideoPreloadMap.TryGetValue(name, out UMediaSource value))
		{
			return value;
		}
		return null;
	}

	public void ClearPreloadMap()
	{
		VideoPreloadMap.Clear();
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		RemoveOnVideoEnd();
		return true;
	}

	public BP_MediaDissolveManagea_C? SpawnOrGetVideoBp()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (VideoBpInternal != null)
		{
			return VideoBp;
		}
		FTransformDouble val = ((AActor)Global.BaseCharacter).D_GetTransform();
		if (!val.IsValid())
		{
			return null;
		}
		VideoBpInternal = ActorSystem.Instance.Spawn(BP_MediaDissolveManagea_C.StaticClass(), val, (AActor)(object)Global.BaseCharacter) as BP_MediaDissolveManagea_C;
		if (VideoBpInternal != null)
		{
			Log.Instance.Info((ELogModule)25, (ELogAuthor)46, "[VideoBp]成功生成VideoBp蓝图", default(ReadOnlySpan<(string, object)>));
			return VideoBpInternal;
		}
		return null;
	}

	public void UpdateVideoBpAttach(bool attachToCharacter)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (VideoBpInternal == null)
		{
			return;
		}
		if (!attachToCharacter)
		{
			DetachVideoBp();
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			Log.Instance.Warn((ELogModule)136, (ELogAuthor)75, "[VideoBp]挂接角色失败:BaseCharacter为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			((AActor)VideoBpInternal).K2_AttachToActor((AActor)(object)baseCharacter, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)1, false, true);
		}
	}

	private void DetachVideoBp()
	{
		BP_MediaDissolveManagea_C? videoBpInternal = VideoBpInternal;
		if (((videoBpInternal != null) ? ((AActor)videoBpInternal).GetAttachParentActor() : null) != null)
		{
			((AActor)VideoBpInternal).K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		}
	}

	public void RemoveVideoBp()
	{
		if (VideoBpInternal != null)
		{
			Log.Instance.Info((ELogModule)25, (ELogAuthor)46, "[VideoBp]成功移除VideoBp蓝图", default(ReadOnlySpan<(string, object)>));
			DetachVideoBp();
			ActorSystem.Instance.Put("VideoBpModel", (AActor)(object)VideoBpInternal, (TClearFunction)null);
			VideoBpInternal = null;
		}
	}

	public void RemoveOnVideoEnd()
	{
		RemoveVideoBp();
		ClearPreloadMap();
	}

	public void RemovePreload()
	{
		ClearPreloadMap();
	}

	public static VideoBpModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new VideoBpModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VideoBpModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
