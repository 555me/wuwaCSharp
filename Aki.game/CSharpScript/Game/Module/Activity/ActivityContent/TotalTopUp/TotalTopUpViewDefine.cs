using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpViewDefine : Singleton
{
	public Dictionary<ETotalTopUpPreviewFunction, Func<TotalTopUpPreviewSubView>> TotalTopUpPreviewSubViewConstructorMap = new Dictionary<ETotalTopUpPreviewFunction, Func<TotalTopUpPreviewSubView>>
	{
		{
			ETotalTopUpPreviewFunction.RolePreview,
			() => new TotalTopUpPreviewRoleSubView()
		},
		{
			ETotalTopUpPreviewFunction.WeaponPreview,
			() => new TotalTopUpPreviewWeaponSubView()
		},
		{
			ETotalTopUpPreviewFunction.Personalized,
			() => new TotalTopUpPreviewPersonalizedSubView()
		},
		{
			ETotalTopUpPreviewFunction.Role37,
			() => new TotalTopUpPreviewRole37SubView()
		},
		{
			ETotalTopUpPreviewFunction.Weapon37,
			() => new TotalTopUpPreviewWeapon37SubView()
		},
		{
			ETotalTopUpPreviewFunction.Crown37,
			() => new TotalTopUpPreviewPersonalized37SubView()
		}
	};

	private static TotalTopUpViewDefine? _instance;

	public static TotalTopUpViewDefine Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TotalTopUpViewDefine();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TotalTopUpViewDefine? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static TotalTopUpViewDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
