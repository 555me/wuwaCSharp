using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRoleSceneVoice : IAudioTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IRoleSceneVoice? FbInstance;

	protected new IRoleSceneVoice_SetValue? PocoInterface;

	public override EAudioType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAudioType.RoleSceneVoice;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int VoiceGroupData
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VoiceGroupData;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.VoiceGroupData;
		}
		set
		{
			GetOrCreatePoco().VoiceGroupData = value;
		}
	}

	private IRoleSceneVoice_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleSceneVoice 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleSceneVoice_SetValue());
	}

	public static IRoleSceneVoice Create(Aki.TDConfigMgr.Action.Fb.IRoleSceneVoice? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleSceneVoice
		{
			FbInstance = instance
		};
	}

	public static IRoleSceneVoice CreateFromSetValue(IRoleSceneVoice_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleSceneVoice
		{
			PocoInterface = value
		};
	}

	public new IRoleSceneVoice_SetValue ToSetValue()
	{
		return new IRoleSceneVoice_SetValue
		{
			Type = Type,
			VoiceGroupData = VoiceGroupData
		};
	}
}
