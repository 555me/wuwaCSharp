using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ActivityAction;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMapUnlockAction : SolarSchoolActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenMapAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolMapUnlockAction _003C_003E4__this;

		public SolarSchoolGamePlayModel model;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMapUnlockAction solarSchoolMapUnlockAction = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					SolarSchoolMapUnlockPanelParam viewParam = new SolarSchoolMapUnlockPanelParam(solarSchoolMapUnlockAction.LocationIds, solarSchoolMapUnlockAction.OnUnlockStarted, solarSchoolMapUnlockAction.OnUnlockFinished);
					UniTask val = model.OpenMapViewAsync(viewParam);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenMapAsync_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				if (!solarSchoolMapUnlockAction.UnlockStarted && !solarSchoolMapUnlockAction.IsDone())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("actionId", solarSchoolMapUnlockAction.ActionId);
					buffer[1] = ("locationIds", string.Join(",", solarSchoolMapUnlockAction.LocationIds));
					instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] MapUnlockAction 地图打开后未起播解锁表现", (ReadOnlySpan<(string, object)>)buffer);
					solarSchoolMapUnlockAction.AcceptUnlockResult = false;
					solarSchoolMapUnlockAction.MarkFailed();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public const string ParamKeyLocationIds = "SolarSchoolLocationIds";

	private readonly List<int> LocationIds = new List<int>();

	private bool AcceptUnlockResult;

	private bool UnlockStarted;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		LocationIds.Clear();
		string text = ActivityActionBase.GetParamString(parameters, "SolarSchoolLocationIds").Trim();
		string[] array = text.Split('|');
		foreach (string text2 in array)
		{
			if (!int.TryParse(text2.Trim(), out var result) || result <= 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("actionId", ActionId);
				buffer[1] = ("locationIds", text);
				buffer[2] = ("invalidLocationId", text2);
				instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] MapUnlockAction 地点列表参数格式错误", (ReadOnlySpan<(string, object)>)buffer);
				LocationIds.Clear();
				break;
			}
			LocationIds.Add(result);
		}
	}

	protected override void OnStart()
	{
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		if (LocationIds.Count == 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] MapUnlockAction 地点列表为空", new ReadOnlySpan<(string, object)>(("actionId", (object)ActionId)));
			MarkFailed();
			return;
		}
		foreach (int locationId in LocationIds)
		{
			if (!SolarSchoolConfig.Instance.GetLocation(locationId).HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("actionId", ActionId);
				buffer[1] = ("locationId", locationId);
				instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] MapUnlockAction 地点配置不存在", (ReadOnlySpan<(string, object)>)buffer);
				MarkFailed();
				return;
			}
		}
		SolarSchoolGamePlayModel instance2 = SolarSchoolGamePlayModel.Instance;
		if (!instance2.HasRootView())
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("actionId", ActionId);
			buffer2[1] = ("locationIds", string.Join(",", LocationIds));
			instance3.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] MapUnlockAction RootView 不存在，无法打开地图", (ReadOnlySpan<(string, object)>)buffer2);
			MarkFailed();
		}
		else
		{
			AcceptUnlockResult = true;
			UnlockStarted = false;
			UniTaskExtensions.Forget(OpenMapAsync(instance2));
		}
	}

	[AsyncStateMachine(typeof(_003COpenMapAsync_003Ed__6))]
	private UniTask OpenMapAsync(SolarSchoolGamePlayModel model)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenMapAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.model = model;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenMapAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnUnlockStarted()
	{
		UnlockStarted = true;
	}

	private void OnUnlockFinished(bool success)
	{
		if (AcceptUnlockResult && !IsDone())
		{
			AcceptUnlockResult = false;
			if (success)
			{
				MarkDone();
			}
			else
			{
				MarkFailed();
			}
		}
	}

	protected override void OnDelete()
	{
		AcceptUnlockResult = false;
	}
}
