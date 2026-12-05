using System;

namespace CSharpScript.Game.Module.SolarSchool;

public abstract class SolarSchoolInProgressStateBase : SolarSchoolTaskStateBase
{
	protected void FinishDay()
	{
		SolarSchoolGamePlayModel.Instance.ChangeState(ESolarSchoolStageStateType.DayEnd);
	}

	public virtual void OnClickGoOut()
	{
		Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前状态不支持【外出】", new ReadOnlySpan<(string, object)>(("state", (object)GetType().Name)));
	}

	public virtual void OnClickMapLocation(int locationId)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("state", GetType().Name);
		buffer[1] = ("locationId", locationId);
		instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前状态不支持点地图地点", (ReadOnlySpan<(string, object)>)buffer);
	}

	public virtual void OnPlayerChooseOption(int locationId, int optionId)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("state", GetType().Name);
		buffer[1] = ("locationId", locationId);
		buffer[2] = ("optionId", optionId);
		instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前状态不支持选地点选项", (ReadOnlySpan<(string, object)>)buffer);
	}

	public virtual void OnPlayerChooseRoleOption(int roleId, int optionId)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("state", GetType().Name);
		buffer[1] = ("roleId", roleId);
		buffer[2] = ("optionId", optionId);
		instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前状态不支持选角色选项", (ReadOnlySpan<(string, object)>)buffer);
	}

	public virtual void OnPlayerChooseBehavior(int behaviorId)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("state", GetType().Name);
		buffer[1] = ("behaviorId", behaviorId);
		instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前状态不支持选行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
