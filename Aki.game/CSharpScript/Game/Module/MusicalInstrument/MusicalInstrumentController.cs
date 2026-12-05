using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Action;
using CSharpScript.Game.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.FlatBuffers;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.MusicalInstrument;

[Controller(0)]
public class MusicalInstrumentController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnter_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MusicalInstrumentController _003C_003E4__this;

		public MusicalInstrumentEnterParam param;

		private MusicalInstrumentSubModel _003CsubModel_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MusicalInstrumentController musicalInstrumentController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_017b;
				}
				Func<MusicalInstrumentSubController> valueOrDefault;
				if (musicalInstrumentController.SubControllerMap.ContainsKey(param.Type) || musicalInstrumentController.IsEntering)
				{
					Log.Instance.Info((ELogModule)340, (ELogAuthor)88, "乐器玩法已存在", new ReadOnlySpan<(string, object)>(("Type", (object)param.Type)));
				}
				else
				{
					valueOrDefault = MusicalInstrumentDefine.MusicalInstrumentSubControllerCreators.GetValueOrDefault(param.Type);
					if (valueOrDefault == null)
					{
						Log.Instance.Error((ELogModule)340, (ELogAuthor)88, $"未找到类型{param.Type}对应的SubController", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						_003CsubModel_003E5__2 = MusicalInstrumentModel.Instance.GetSubModel(param.Type);
						if (!param.QteId.HasValue)
						{
							goto IL_014f;
						}
						MusicalInstrumentQteData qteData = musicalInstrumentController.GetQteData(param.QteId.Value);
						if (qteData != null)
						{
							_003CsubModel_003E5__2?.SetQteData(qteData);
							goto IL_014f;
						}
					}
				}
				goto end_IL_000e;
				IL_014f:
				MusicalInstrumentSubController musicalInstrumentSubController = valueOrDefault();
				musicalInstrumentController.SubControllerMap[param.Type] = musicalInstrumentSubController;
				musicalInstrumentController.IsEntering = true;
				musicalInstrumentController.MuteOtherAudio();
				goto IL_017b;
				IL_017b:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = musicalInstrumentSubController.OnEnter(param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnter_003Ed__9>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (!val.GetResult())
					{
						musicalInstrumentController.ResumeOtherAudio();
						Log.Instance.Info((ELogModule)340, (ELogAuthor)88, "乐器玩法进入失败", new ReadOnlySpan<(string, object)>(("Type", (object)param.Type)));
						musicalInstrumentController.SubControllerMap.Remove(param.Type);
						_003CsubModel_003E5__2?.ClearQteData();
					}
					else
					{
						Log.Instance.Info((ELogModule)340, (ELogAuthor)88, "乐器玩法进入完成", new ReadOnlySpan<(string, object)>(("Type", (object)param.Type)));
					}
				}
				finally
				{
					if (num < 0)
					{
						musicalInstrumentController.IsEntering = false;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsubModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsubModel_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExit_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MusicalInstrumentController _003C_003E4__this;

		public MusicalInstrumentExitParam param;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MusicalInstrumentController musicalInstrumentController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00ee;
				}
				MusicalInstrumentSubController valueOrDefault = default;
				if (musicalInstrumentController.IsEntering)
				{
					Log.Instance.Info((ELogModule)340, (ELogAuthor)88, "乐器玩法进入中，取消进入流程", new ReadOnlySpan<(string, object)>(("Type", (object)param.Type)));
					musicalInstrumentController.SubControllerMap.GetValueOrDefault(param.Type)?.CancelEnter();
					result = false;
				}
				else if (musicalInstrumentController.IsExiting)
				{
					result = false;
				}
				else
				{
					valueOrDefault = musicalInstrumentController.SubControllerMap.GetValueOrDefault(param.Type);
					if (valueOrDefault != null)
					{
						musicalInstrumentController.IsExiting = true;
						goto IL_00ee;
					}
					Log.Instance.Error((ELogModule)340, (ELogAuthor)88, "乐器玩法不存在", new ReadOnlySpan<(string, object)>(("Type", (object)param.Type)));
					result = false;
				}
				goto end_IL_000e;
				IL_00ee:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = valueOrDefault.OnExit(param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExit_003Ed__10>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						musicalInstrumentController.IsExiting = false;
					}
				}
				musicalInstrumentController.ResumeOtherAudio();
				Log.Instance.Info((ELogModule)340, (ELogAuthor)88, "乐器玩法退出完成", new ReadOnlySpan<(string, object)>(("Type", (object)param.Type)));
				musicalInstrumentController.SubControllerMap.Remove(param.Type);
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private readonly Dictionary<EInstrumentType, MusicalInstrumentSubController> SubControllerMap = new Dictionary<EInstrumentType, MusicalInstrumentSubController>();

	private bool IsEntering;

	private bool IsExiting;

	private const int INSTRUMENT_QTE_CONFIG_FB_LRU_CAPACITY = 50;

	private readonly CacheLru<int, IInstrumentQteConfig> QteConfigFbLru = new CacheLru<int, IInstrumentQteConfig>(50, (Func<int, IInstrumentQteConfig>)((int configId) =>
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ByteBuffer val = FbFileLoader.LoadBytes($"{UBlueprintPathsLibrary.ProjectContentDir()}Aki/Config/UniverseEditorConfig/InstrumentQteConfigs/{configId}.bytes");
		return (val == null) ? null : IInstrumentQteConfig.Create(IInstrumentQteConfig.Create((Nullable)IInstrumentQteConfig.GetRootAsIInstrumentQteConfig(val)));
	}));

	private static MusicalInstrumentController? _Instance;

	public static MusicalInstrumentController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)19034, (Action<IMessage, CallbackStatus>)OnZitherPlayNoteNotify);
		return true;
	}

	private void OnZitherPlayNoteNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		ZitherPlayNoteNotify val = (ZitherPlayNoteNotify)msg;
		if (!string.IsNullOrEmpty(val.Note))
		{
			long creatureDataId = MathUtils.Instance.LongToNumber(val.EntityId);
			EntityHandle? entity = CreatureModel.Instance.GetEntity(creatureDataId);
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 == null) ? null : ((Entity)entity2).GetComponent<BaseActorComponent>()?.Owner);
			}
			AActor val2 = (AActor)obj;
			if (val2 != null)
			{
				AudioSystem.Instance.PostEvent(val.Note, val2, (Nullable)new PostEventArgs
				{
					StopWhenOwnerDestroyed = true
				});
			}
		}
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)19034);
		SubControllerMap.Clear();
		IsEntering = false;
		IsExiting = false;
		return true;
	}

	private MusicalInstrumentQteData? GetQteData(int qteId)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		IInstrumentQteConfig val = QteConfigFbLru.Get(qteId);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)340, (ELogAuthor)88, "乐器玩法:读取乐器Qte配置FB数据失败", new ReadOnlySpan<(string, object)>(("QteId", (object)qteId)));
			return null;
		}
		List<List<int>> qteSequence = val.QteSequence;
		EInstrumentType instrumentType = val.InstrumentType;
		string preludeAsset = val.PreludeAsset;
		List<MusicalInstrumentQteItemData> list = new List<MusicalInstrumentQteItemData>();
		foreach (List<int> item in qteSequence)
		{
			list.Add(new MusicalInstrumentQteItemData
			{
				RowIndex = item[0],
				ColumnIndex = item[1],
				Finished = false,
				IsFocus = false
			});
		}
		list[0].IsFocus = true;
		return new MusicalInstrumentQteData
		{
			InstrumentType = instrumentType,
			QteId = qteId,
			ItemDataList = list,
			AudioEvent = AudioSystem.Instance.parseAudioEventPath(preludeAsset)
		};
	}

	[AsyncStateMachine(typeof(_003CEnter_003Ed__9))]
	public UniTask Enter(MusicalInstrumentEnterParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnter_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnter_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExit_003Ed__10))]
	public UniTask<bool> Exit(MusicalInstrumentExitParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExit_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExit_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public MusicalInstrumentSubController? GetSubController(EInstrumentType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return SubControllerMap.GetValueOrDefault(type);
	}

	public void SyncServerRequest(string @event)
	{
		ZitherPlayNotePush val = ZitherPlayNotePush.Create();
		val.Note = @event;
		Net.Instance.Send((EPushMessageId)16749, (IMessage)(object)val);
	}

	private void MuteOtherAudio()
	{
		AudioSystem.Instance.SetState("instrument_game_mode", "mute_other_bgm", true);
	}

	private void ResumeOtherAudio()
	{
		AudioSystem.Instance.SetState("instrument_game_mode", "none", true);
	}

	public static MusicalInstrumentController GetOrCreateInstance()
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
		_Instance = new MusicalInstrumentController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MusicalInstrumentController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
