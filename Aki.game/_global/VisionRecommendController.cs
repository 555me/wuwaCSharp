using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

public class VisionRecommendController : UiControllerBase
{
	private static VisionRecommendController? _Instance;

	public static VisionRecommendController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnMainRoleChanged);
		EventSystem.Instance.Add<int>(EEventName.RoleInfoUpdate, OnRoleInfoUpdate);
		EventSystem.Instance.Add<int>(EEventName.ActiveRole, OnActiveRole);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnMainRoleChanged);
		EventSystem.Instance.Remove(EEventName.RoleInfoUpdate, (Delegate)new Action<int>(OnRoleInfoUpdate));
		EventSystem.Instance.Remove(EEventName.ActiveRole, (Delegate)new Action<int>(OnActiveRole));
	}

	private void OnRoleInfoUpdate(int roleId)
	{
		RequestRoleVisionRecommendData(roleId);
		RequestRoleVisionRecommendAttr(roleId);
	}

	private void OnMainRoleChanged()
	{
		int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
		if (curSelectMainRoleId.HasValue)
		{
			VisionRecommendModel.Instance.ClearRoleRecommendData(curSelectMainRoleId.Value);
			RequestRoleVisionRecommendData(curSelectMainRoleId.Value);
			RequestRoleVisionRecommendAttr(curSelectMainRoleId.Value);
		}
	}

	private void OnActiveRole(int roleId)
	{
		RequestRoleVisionRecommendData(roleId);
		RequestRoleVisionRecommendAttr(roleId);
	}

	public void RequestRoleVisionRecommendData(int roleId)
	{
		PhantomFetterRecommendRequest val = PhantomFetterRecommendRequest.Create();
		val.RoleId = roleId;
		Net.Instance.Call((ERequestMessageId)27718, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PhantomFetterRecommendResponse data = (PhantomFetterRecommendResponse)msg;
			VisionRecommendModel.Instance.OnRoleRecommendData(roleId, data);
		}), 0);
	}

	public void RequestRoleVisionRecommendAttr(int roleId)
	{
		PhantomAttrRecommendRequest val = PhantomAttrRecommendRequest.Create();
		val.RoleId = roleId;
		Net.Instance.Call((ERequestMessageId)23725, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PhantomAttrRecommendResponse data = (PhantomAttrRecommendResponse)msg;
			VisionRecommendModel.Instance.OnRoleRecommendAttrData(roleId, data);
		}), 0);
	}

	public static VisionRecommendController GetOrCreateInstance()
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
		_Instance = new VisionRecommendController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VisionRecommendController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
