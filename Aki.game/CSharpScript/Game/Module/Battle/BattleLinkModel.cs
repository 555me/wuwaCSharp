using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Sequence.Common_Seq.Video.SplitScreen;
using AkiClient.Game.Aki.Sequence.Common_Seq.Video.SplitScreen.SplitScreenData;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.DreamLink;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.RoleUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Module.Battle;

[Model(0)]
public class BattleLinkModel : ModelBase
{
	private enum ELinkTriggerStep
	{
		Start,
		Role1End,
		Role2End,
		Role3End
	}

	public class LinkRoleData
	{
		public int RoleId;

		public UClass? SeqBpClass;

		public UAnimSequence? Anim;

		public USkeletalMesh? Mesh;

		public UAnimMontage? Montage;

		public BP_SplitScreenCharacterData_C? DataAsset;

		public Dictionary<string, UAnimSequence>? WeaponAnimMap;

		public Dictionary<string, USkeletalMesh>? WeaponMeshMap;
	}

	public class LinkRoleMorphData
	{
		public int RoleId;

		public LinkRoleData? LinkRoleData;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAnim_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int roleId;

		public string path;

		public BattleLinkModel _003C_003E4__this;

		public int? modelId;

		public bool isWeapon;

		public string weaponKey;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					int roleId = this.roleId;
					string path = this.path;
					BattleLinkModel battleLinkModel = _003C_003E4__this;
					int? modelId = this.modelId;
					bool isWeapon = this.isWeapon;
					string weaponKey = this.weaponKey;
					CustomPromise tcs = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UAnimSequence>(path, (Action<UAnimSequence, string>)((UAnimSequence? obj, string _) =>
					{
						if (obj == null)
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("roleId", roleId);
							buffer[1] = ("path", path);
							instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]加载anim失败", (ReadOnlySpan<(string, object)>)buffer);
						}
						else
						{
							LinkRoleData linkRoleData = battleLinkModel.GetLinkRoleData(roleId, modelId);
							if (linkRoleData != null)
							{
								if (!isWeapon)
								{
									linkRoleData.Anim = obj;
								}
								else
								{
									LinkRoleData linkRoleData2 = linkRoleData;
									if (linkRoleData2.WeaponAnimMap == null)
									{
										linkRoleData2.WeaponAnimMap = new Dictionary<string, UAnimSequence>();
									}
									linkRoleData.WeaponAnimMap[weaponKey] = obj;
								}
							}
						}
						tcs.SetResult();
					}), 100, "js_undefined");
					UniTask promise = tcs.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadAnim_003Ed__46>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCharacterDataAsset_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLinkModel _003C_003E4__this;

		public int roleId;

		public int modelId;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					BattleLinkModel battleLinkModel = _003C_003E4__this;
					int roleId = this.roleId;
					int modelId = this.modelId;
					CustomPromise tcs = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<BP_SplitScreenCharacterData_C>(path, (Action<BP_SplitScreenCharacterData_C, string>)((BP_SplitScreenCharacterData_C? obj, string _) =>
					{
						if (obj == null)
						{
							Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]加载角色DA失败", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							LinkRoleData linkRoleData = battleLinkModel.GetLinkRoleData(roleId, modelId);
							if (linkRoleData != null)
							{
								linkRoleData.DataAsset = obj;
							}
						}
						tcs.SetResult();
					}), 100, "js_undefined");
					UniTask promise = tcs.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadCharacterDataAsset_003Ed__45>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCharacterRes_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLinkModel _003C_003E4__this;

		public List<int> roleIdList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkModel battleLinkModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					battleLinkModel.LoadCharacterPromises = new List<UniTask>();
					bool flag = !battleLinkModel.CheckInDreamLink();
					List<int>.Enumerator enumerator = roleIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (flag)
							{
								if (battleLinkModel.ModelIdMap != null && battleLinkModel.ModelIdMap.TryGetValue(current, out var value))
								{
									battleLinkModel.PushLoadCharacterResPromise(current, value, isNewLink: true);
								}
								if (battleLinkModel.MorphModelIdMap != null && battleLinkModel.MorphModelIdMap.TryGetValue(current, out var value2))
								{
									battleLinkModel.PushLoadCharacterResPromise(current, value2, isNewLink: true);
								}
							}
							else
							{
								battleLinkModel.PushLoadCharacterResPromise(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)battleLinkModel.LoadCharacterPromises);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadCharacterRes_003Ed__42>(ref val2, ref this);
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
				battleLinkModel.LoadCharacterPromises = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadDataAsset_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<int> roleIdList;

		public BattleLinkModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkModel battleLinkModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<int>.Enumerator enumerator = roleIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							battleLinkModel.GetRoleConfig(current, out var linkConfig, out var battleLinkCharacter);
							LinkCharacter value;
							if (linkConfig.HasValue)
							{
								value = linkConfig.Value;
								int id = value.Id;
								value = linkConfig.Value;
								list.Add(battleLinkModel.LoadCharacterDataAsset(current, id, value.CharacterDataAsset));
							}
							else if (battleLinkCharacter.HasValue)
							{
								BattleLinkCharacter value2 = battleLinkCharacter.Value;
								int id2 = value2.Id;
								value2 = battleLinkCharacter.Value;
								list.Add(battleLinkModel.LoadCharacterDataAsset(current, id2, value2.CharacterDataAsset));
							}
							else
							{
								Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]找不到roleId的配置", new ReadOnlySpan<(string, object)>(("roleid", (object)current)));
							}
							Dictionary<int, int>? morphModelIdMap = battleLinkModel.MorphModelIdMap;
							if (morphModelIdMap != null && morphModelIdMap.ContainsKey(current))
							{
								Nullable morphRoleConfig = battleLinkModel.GetMorphRoleConfig(current);
								if (morphRoleConfig.HasValue)
								{
									value = morphRoleConfig.Value;
									int id3 = value.Id;
									value = morphRoleConfig.Value;
									list.Add(battleLinkModel.LoadCharacterDataAsset(current, id3, value.CharacterDataAsset));
								}
								else
								{
									Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]找不到roleId的变身配置", new ReadOnlySpan<(string, object)>(("roleid", (object)current)));
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadDataAsset_003Ed__41>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadMainBp_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLinkModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkModel battleLinkModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					BattleLinkModel battleLinkModel2 = _003C_003E4__this;
					CustomPromise tcs = new CustomPromise();
					bool checkInDreamLink = battleLinkModel.CheckInDreamLink();
					string text = (checkInDreamLink ? "/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/BP_SplitScreen.BP_SplitScreen_C" : "/Game/Aki/Sequence/Common_Seq/Video/SplitScreen/BP_SplitScreen_New.BP_SplitScreen_New_C");
					ResourceSystem.Instance.LoadAsync<UClass>(text, (Action<UClass, string>)((UClass? obj, string _) =>
					{
						//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
						//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
						//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
						//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
						//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
						//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
						if (obj == null)
						{
							Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]加载BP_SplitScreen失败", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							if (battleLinkModel2.MainBp.HasValue)
							{
								if (battleLinkModel2.MainBp.IsT1)
								{
									ActorSystem.Instance.Put("BattleLinkModel.LoadMainBp", (AActor)(object)battleLinkModel2.MainBp.AsT1, (TClearFunction)null);
								}
								else if (battleLinkModel2.MainBp.IsT2)
								{
									ActorSystem.Instance.Put("BattleLinkModel.LoadMainBp", (AActor)(object)battleLinkModel2.MainBp.AsT2, (TClearFunction)null);
								}
							}
							AActor val2 = ActorSystem.Instance.Get(obj.ClassStackOnlyPtr, MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
							if (checkInDreamLink)
							{
								battleLinkModel2.MainBp = OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C>.op_Implicit((BP_SplitScreen_C)(object)val2);
							}
							else
							{
								battleLinkModel2.MainBp = OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C>.op_Implicit((BP_SplitScreen_New_C)(object)val2);
							}
						}
						tcs.SetResult();
					}), 100, "js_undefined");
					UniTask promise = tcs.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadMainBp_003Ed__44>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadMesh_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int roleId;

		public string path;

		public BattleLinkModel _003C_003E4__this;

		public int? modelId;

		public bool isWeapon;

		public string weaponKey;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					int roleId = this.roleId;
					string path = this.path;
					BattleLinkModel battleLinkModel = _003C_003E4__this;
					int? modelId = this.modelId;
					bool isWeapon = this.isWeapon;
					string weaponKey = this.weaponKey;
					CustomPromise tcs = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<USkeletalMesh>(path, (Action<USkeletalMesh, string>)((USkeletalMesh? obj, string _) =>
					{
						if (obj == null)
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("roleId", roleId);
							buffer[1] = ("path", path);
							instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]加载Mesh失败", (ReadOnlySpan<(string, object)>)buffer);
						}
						else
						{
							LinkRoleData linkRoleData = battleLinkModel.GetLinkRoleData(roleId, modelId);
							if (linkRoleData != null)
							{
								if (!isWeapon)
								{
									linkRoleData.Mesh = obj;
								}
								else
								{
									LinkRoleData linkRoleData2 = linkRoleData;
									if (linkRoleData2.WeaponMeshMap == null)
									{
										linkRoleData2.WeaponMeshMap = new Dictionary<string, USkeletalMesh>();
									}
									linkRoleData.WeaponMeshMap[weaponKey] = obj;
								}
							}
						}
						tcs.SetResult();
					}), 100, "js_undefined");
					UniTask promise = tcs.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadMesh_003Ed__49>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadRoleBp_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLinkModel _003C_003E4__this;

		public int roleId;

		public int? modelId;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					BattleLinkModel battleLinkModel = _003C_003E4__this;
					int roleId = this.roleId;
					int? modelId = this.modelId;
					CustomPromise tcs = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UClass>(path, (Action<UClass, string>)((UClass? obj, string _) =>
					{
						if (obj == null)
						{
							Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]加载角色SeqBp失败", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							LinkRoleData linkRoleData = battleLinkModel.GetLinkRoleData(roleId, modelId);
							if (linkRoleData != null)
							{
								linkRoleData.SeqBpClass = obj;
							}
						}
						tcs.SetResult();
					}), 100, "js_undefined");
					UniTask promise = tcs.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadRoleBp_003Ed__47>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSeq_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string path;

		public BattleLinkModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					string path = this.path;
					BattleLinkModel battleLinkModel = _003C_003E4__this;
					CustomPromise tcs = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<ULevelSequence>(path, (Action<ULevelSequence, string>)((ULevelSequence? obj, string _) =>
					{
						if (obj == null)
						{
							Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]加载Seq失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
						}
						else if (path == "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/SC3_Connect_Skill.SC3_Connect_Skill" || path == "/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC3_Connect_Skill_New.SC3_Connect_Skill_New")
						{
							battleLinkModel.ThreeRoleSeq = obj;
						}
						else
						{
							battleLinkModel.TwoRoleSeq = obj;
						}
						tcs.SetResult();
					}), 100, "js_undefined");
					UniTask promise = tcs.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSeq_003Ed__48>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSplitScreenRes_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLinkModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkModel battleLinkModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>(3) { battleLinkModel.LoadMainBp() };
					if (battleLinkModel.CheckInDreamLink())
					{
						list.Add(battleLinkModel.LoadSeq("/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/SC3_Connect_Skill.SC3_Connect_Skill"));
						list.Add(battleLinkModel.LoadSeq("/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/SC2_Connect_Skill.SC2_Connect_Skill"));
					}
					else
					{
						list.Add(battleLinkModel.LoadSeq("/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC3_Connect_Skill_New.SC3_Connect_Skill_New"));
						list.Add(battleLinkModel.LoadSeq("/Game/Aki/Character/SequenceCamera/Connet_Skill_Seq/NewLink/SC2_Connect_Skill_New.SC2_Connect_Skill_New"));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSplitScreenRes_003Ed__40>(ref val2, ref this);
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

	private const int THREE_ROLE = 3;

	private const int TWO_ROLE = 2;

	private const int ACTIVITY_ID = 102600001;

	private const int LINK_COMMON_PARAM_ROW = 1;

	private const string DEFAULT_COMP_NAME = "WeaponCase";

	private OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C> MainBp;

	private ULevelSequence? ThreeRoleSeq;

	private ULevelSequence? TwoRoleSeq;

	private Dictionary<int, LinkRoleData>? LinkRoleDataMap;

	private Dictionary<int, LinkRoleMorphData>? LinkRoleMorphDataMap;

	private int InstanceId = -1;

	private int PlayerRoleId = -1;

	private List<int>? RoleIdList;

	private bool IsThreeRoleTeam;

	private bool IsTwoRoleTeam;

	private int OneRoleTeammateRoleId;

	private List<int>? LinkEntityIds;

	private int? LinkDuration;

	private bool IsLinkSkillInCd;

	private Dictionary<int, List<int>>? PreloadRoleIdsMap;

	private List<int>? PreloadRoleIds;

	private Dictionary<int, int>? ModelIdMap;

	private Dictionary<int, int>? MorphModelIdMap;

	private List<UniTask>? LoadCharacterPromises;

	private int PreloadConfigId;

	public bool NewLinkGmTest;

	private ELinkStatus LinkStatus;

	private ENewLinkStatus NewLinkStatus;

	private int NewLinkId;

	private static BattleLinkModel? _Instance;

	public static BattleLinkModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		if (MainBp.HasValue)
		{
			if (MainBp.IsT1)
			{
				ActorSystem.Instance.Put("BattleLinkModel.OnLeaveLevel", (AActor)(object)MainBp.AsT1, (TClearFunction)null);
			}
			else if (MainBp.IsT2)
			{
				ActorSystem.Instance.Put("BattleLinkModel.OnLeaveLevel", (AActor)(object)MainBp.AsT2, (TClearFunction)null);
			}
		}
		MainBp.Clear();
		ThreeRoleSeq = null;
		TwoRoleSeq = null;
		LinkRoleDataMap?.Clear();
		LinkRoleMorphDataMap?.Clear();
		InstanceId = -1;
		PlayerRoleId = -1;
		IsThreeRoleTeam = false;
		IsTwoRoleTeam = false;
		PreloadRoleIds = null;
		IsLinkSkillInCd = false;
		LinkEntityIds = null;
		LinkStatus = ELinkStatus.None;
		NewLinkStatus = ENewLinkStatus.None;
		NewLinkId = 0;
		NewLinkGmTest = false;
		PreloadConfigId = 0;
		return true;
	}

	private void ClearRoleRes(List<int> roleIdList)
	{
		if (PreloadRoleIds != null)
		{
			List<int> list = new List<int>();
			foreach (int preloadRoleId in PreloadRoleIds)
			{
				if (!roleIdList.Contains(preloadRoleId))
				{
					list.Add(preloadRoleId);
					LinkRoleDataMap?.Remove(preloadRoleId);
					LinkRoleMorphDataMap?.Remove(preloadRoleId);
				}
			}
			{
				foreach (int item in list)
				{
					PreloadRoleIds.Remove(item);
				}
				return;
			}
		}
		LinkRoleDataMap?.Clear();
		LinkRoleMorphDataMap?.Clear();
	}

	private List<int>? GetPreloadRoleIds()
	{
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (CheckInNewBattleLink())
		{
			return RoleIdList;
		}
		if (CheckInSpecialBattleLink())
		{
			if (PreloadConfigId != 0)
			{
				Nullable linkPreloadConfig = BattleLinkConfig.Instance.GetLinkPreloadConfig(PreloadConfigId);
				if (linkPreloadConfig.HasValue)
				{
					LinkPreload value = linkPreloadConfig.Value;
					int roleIdListLength = value.RoleIdListLength;
					List<int> list = new List<int>(roleIdListLength);
					for (int i = 0; i < roleIdListLength; i++)
					{
						list.Add(value.RoleIdList(i));
					}
					Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
					object obj;
					if (!linkParam.HasValue)
					{
						obj = null;
					}
					else
					{
						LinkParam valueOrDefault = linkParam.GetValueOrDefault();
						obj = valueOrDefault.ChangeGenderMap();
					}
					Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
					for (int j = 0; j < list.Count; j++)
					{
						int num = list[j];
						int num2 = num;
						if (dictionary != null && dictionary.ContainsKey(num))
						{
							Nullable mainRoleById = RoleConfig.Instance.GetMainRoleById(num);
							if (mainRoleById.HasValue)
							{
								MainRoleConfig value2 = mainRoleById.Value;
								if (value2.Gender != (int)PlayerInfoModel.Instance.GetPlayerGender())
								{
									num2 = dictionary.GetValueOrDefault(num, num);
									list[list.IndexOf(num)] = num2;
								}
							}
						}
						Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(num2);
						int? num3;
						if (!roleConfig.HasValue)
						{
							num3 = null;
						}
						else
						{
							RoleInfo valueOrDefault2 = roleConfig.GetValueOrDefault();
							num3 = valueOrDefault2.MeshId;
						}
						int? num4 = num3;
						if (num4 != 0)
						{
							if (ModelIdMap == null)
							{
								ModelIdMap = new Dictionary<int, int>();
							}
							ModelIdMap[num2] = num4.Value;
						}
					}
					return list;
				}
			}
			return null;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (PreloadRoleIdsMap == null)
		{
			Nullable activityConfig = DreamLinkConfig.Instance.GetActivityConfig(102600001);
			if (!activityConfig.HasValue)
			{
				return null;
			}
			RogueWhiteCat value3 = activityConfig.Value;
			Dictionary<int, string> dictionary2 = value3.PreloadRoleIds();
			PreloadRoleIdsMap = new Dictionary<int, List<int>>();
			foreach (KeyValuePair<int, string> item in dictionary2)
			{
				string[] array = item.Value.Split(';');
				List<int> list2 = new List<int>(array.Length);
				for (int k = 0; k < array.Length; k++)
				{
					list2.Add(int.Parse(array[k]));
				}
				PreloadRoleIdsMap[item.Key] = list2;
			}
		}
		if (!PreloadRoleIdsMap.TryGetValue(instanceId, out List<int> value4))
		{
			return RoleIdList;
		}
		return value4;
	}

	public void SetRoleIdList(List<int> roleIdList)
	{
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		RoleIdList = new List<int>(roleIdList);
		bool flag = true;
		if (CheckInNewBattleLink())
		{
			List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems();
			ModelIdMap?.Clear();
			MorphModelIdMap?.Clear();
			OneRoleTeammateRoleId = 0;
			Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
			foreach (SceneTeamItem item in teamItems)
			{
				int baseRoleId = RoleConfig.Instance.GetBaseRoleId(item.GetConfigId);
				if (!roleIdList.Contains(baseRoleId))
				{
					continue;
				}
				WorldEntity? worldEntity = (CreatureModel.Instance?.GetEntity(item.GetCreatureDataId()))?.Entity;
				int valueOrDefault = ((worldEntity == null) ? ((int?)null) : ((Entity)worldEntity).GetComponent<CreatureDataComponent>()?.GetModelId()).GetValueOrDefault();
				if (valueOrDefault != 0)
				{
					if (ModelIdMap == null)
					{
						ModelIdMap = new Dictionary<int, int>();
					}
					ModelIdMap[baseRoleId] = valueOrDefault;
				}
				if (!linkParam.HasValue)
				{
					continue;
				}
				LinkParam valueOrDefault2 = linkParam.GetValueOrDefault();
				if (valueOrDefault2.MorphModelIdMap().TryGetValue(valueOrDefault, out var value))
				{
					if (MorphModelIdMap == null)
					{
						MorphModelIdMap = new Dictionary<int, int>();
					}
					MorphModelIdMap[baseRoleId] = value;
				}
			}
			if (teamItems.Count == 1)
			{
				int linkIdByRoleIdList = RogueBattleModel.Instance.GetLinkIdByRoleIdList(roleIdList);
				Nullable linkDataConfig = BattleLinkConfig.Instance.GetLinkDataConfig(linkIdByRoleIdList);
				if (linkDataConfig.HasValue)
				{
					LinkData value2 = linkDataConfig.Value;
					if (value2.IsEnableOneRoleBurst != 0)
					{
						value2 = linkDataConfig.Value;
						int oneRoleBurstTeammateId = value2.OneRoleBurstTeammateId;
						Nullable roleConfig = BattleLinkConfig.Instance.GetRoleConfig(oneRoleBurstTeammateId);
						if (roleConfig.HasValue)
						{
							LinkCharacter value3 = roleConfig.Value;
							int roleId = value3.RoleId;
							if (ModelIdMap != null)
							{
								ModelIdMap[roleId] = oneRoleBurstTeammateId;
							}
							roleIdList.Add(roleId);
							OneRoleTeammateRoleId = roleId;
						}
					}
				}
			}
		}
		else if (CheckInSpecialBattleLink())
		{
			flag = false;
		}
		IsThreeRoleTeam = false;
		IsTwoRoleTeam = false;
		if (roleIdList.Count == 3)
		{
			IsThreeRoleTeam = true;
		}
		else if (roleIdList.Count == 2)
		{
			IsTwoRoleTeam = true;
		}
		if (IsThreeRoleTeam || IsTwoRoleTeam)
		{
			int num = roleIdList[0];
			if (flag)
			{
				SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
				if (getCurrentTeamItem != null)
				{
					num = RoleConfig.Instance.GetBaseRoleId(getCurrentTeamItem.GetConfigId);
				}
			}
			List<int> list = new List<int>(roleIdList);
			list.Remove(num);
			list.Insert(1, num);
			RoleIdList = list;
			PlayerRoleId = num;
		}
		else
		{
			PlayerRoleId = -1;
		}
	}

	public CustomPromise<bool> PreloadRes()
	{
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise<bool> tcs = new CustomPromise<bool>();
		if (PreloadRoleIds != null && RoleIdList != null && PreloadRoleIds.Count >= RoleIdList.Count)
		{
			bool flag = true;
			int count = RoleIdList.Count;
			for (int i = 0; i < count; i++)
			{
				if (!PreloadRoleIds.Contains(RoleIdList[i]))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				tcs.SetResult(true);
				return tcs;
			}
		}
		PreloadRoleIds = GetPreloadRoleIds() ?? new List<int>();
		List<int> roleIdList = PreloadRoleIds;
		if (LinkRoleDataMap == null)
		{
			LinkRoleDataMap = new Dictionary<int, LinkRoleData>();
		}
		foreach (int item in roleIdList)
		{
			LinkRoleData value = new LinkRoleData
			{
				RoleId = item
			};
			LinkRoleDataMap[item] = value;
			Dictionary<int, int>? morphModelIdMap = MorphModelIdMap;
			if (morphModelIdMap != null && morphModelIdMap.ContainsKey(item))
			{
				if (LinkRoleMorphDataMap == null)
				{
					LinkRoleMorphDataMap = new Dictionary<int, LinkRoleMorphData>();
				}
				if (!LinkRoleMorphDataMap.ContainsKey(item))
				{
					LinkRoleData linkRoleData = new LinkRoleData
					{
						RoleId = item
					};
					LinkRoleMorphData value2 = new LinkRoleMorphData
					{
						RoleId = item,
						LinkRoleData = linkRoleData
					};
					LinkRoleMorphDataMap[item] = value2;
				}
			}
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(LoadSplitScreenRes(), (Action)(() =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(LoadDataAsset(roleIdList), (Action)(() =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(LoadCharacterRes(roleIdList), (Action)(() =>
				{
					InitMainBp();
					ResetMainBp();
					tcs.SetResult(true);
				})), (Action<Exception>)((Exception _) =>
				{
					tcs.SetResult(false);
				}), true);
			})), (Action<Exception>)((Exception _) =>
			{
				tcs.SetResult(false);
			}), true);
		})), (Action<Exception>)((Exception _) =>
		{
			tcs.SetResult(false);
		}), true);
		return tcs;
	}

	public CustomPromise<bool> PreloadTeamRoleRes()
	{
		List<int> teamRoleConfigIdList = SceneTeamModel.Instance.GetTeamRoleConfigIdList(onlyMyRole: false, getBaseRoleId: true);
		if (teamRoleConfigIdList != null)
		{
			SetRoleIdList(teamRoleConfigIdList);
			ClearRoleRes(teamRoleConfigIdList);
		}
		else
		{
			ClearRoleRes(new List<int>());
		}
		return PreloadRes();
	}

	public void SetPreloadConfigId(int id)
	{
		if (BattleLinkConfig.Instance.GetLinkPreloadConfig(id).HasValue)
		{
			PreloadConfigId = id;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadSplitScreenRes_003Ed__40))]
	private UniTask LoadSplitScreenRes()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSplitScreenRes_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSplitScreenRes_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadDataAsset_003Ed__41))]
	private UniTask LoadDataAsset(List<int> roleIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDataAsset_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleIdList = roleIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDataAsset_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadCharacterRes_003Ed__42))]
	private UniTask LoadCharacterRes(List<int> roleIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCharacterRes_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleIdList = roleIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCharacterRes_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PushLoadCharacterResPromise(int roleId, int? modelId = null, bool isNewLink = false)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		List<UniTask> loadCharacterPromises = LoadCharacterPromises;
		int num2;
		BP_SplitScreenCharacterData_C? bP_SplitScreenCharacterData_C;
		if (modelId.HasValue)
		{
			int? num = modelId;
			Dictionary<int, int>? morphModelIdMap = MorphModelIdMap;
			num2 = ((num == ((morphModelIdMap != null) ? DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)morphModelIdMap, roleId) : ((int?)null))) ? 1 : 0);
			if (num2 != 0)
			{
				bP_SplitScreenCharacterData_C = LinkRoleMorphDataMap?.GetValueOrDefault(roleId)?.LinkRoleData?.DataAsset;
				goto IL_00a4;
			}
		}
		else
		{
			num2 = 0;
		}
		bP_SplitScreenCharacterData_C = LinkRoleDataMap?.GetValueOrDefault(roleId)?.DataAsset;
		goto IL_00a4;
		IL_00a4:
		BP_SplitScreenCharacterData_C bP_SplitScreenCharacterData_C2 = bP_SplitScreenCharacterData_C;
		if (bP_SplitScreenCharacterData_C2 != null)
		{
			UClassStackOnlyPtr val = bP_SplitScreenCharacterData_C2.CharacterActorClass.Get();
			if (val.IsValid())
			{
				loadCharacterPromises.Add(LoadRoleBp(path: UKismetSystemLibrary.GetPathName((UObject)(object)ClassExtension.ToClass(val)), roleId: roleId, modelId: modelId));
			}
			if (bP_SplitScreenCharacterData_C2.Cos_Pose_AnimSequence != null)
			{
				loadCharacterPromises.Add(LoadAnim(path: UKismetSystemLibrary.GetPathName((UObject)(object)bP_SplitScreenCharacterData_C2.Cos_Pose_AnimSequence), roleId: roleId, modelId: modelId));
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]找不到角色对应的DA", new ReadOnlySpan<(string, object)>(("roleid", (object)roleId)));
		}
		Nullable battleLinkCharacter = null;
		Nullable linkConfig;
		if (num2 != 0)
		{
			linkConfig = GetMorphRoleConfig(roleId);
		}
		else
		{
			GetRoleConfig(roleId, out linkConfig, out battleLinkCharacter);
		}
		RoleInfo valueOrDefault;
		if (linkConfig.HasValue)
		{
			LinkCharacter value = linkConfig.Value;
			if (value.NeedLoadMesh == 1)
			{
				Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
				int? num3;
				if (!roleConfig.HasValue)
				{
					num3 = null;
				}
				else
				{
					valueOrDefault = roleConfig.GetValueOrDefault();
					num3 = valueOrDefault.MeshId;
				}
				int? num4 = num3;
				if (num4 != 0)
				{
					SModelConfig? dataTableRowFromName = DataTableUtil.GetDataTableRowFromName<SModelConfig>(EDataTable.ModelConfig, num4.ToString());
					Nullable val2 = ((dataTableRowFromName != null) ? new Nullable(((FSoftObjectPtr)dataTableRowFromName.网格体).GetAssetPathName()) : ((Nullable)null));
					Nullable val3 = val2;
					FName nAME_None = FName.NAME_None;
					if (!val3.HasValue || val3.GetValueOrDefault() != nAME_None)
					{
						loadCharacterPromises.Add(LoadMesh(roleId, modelId, val2.ToString()));
					}
				}
			}
			if (isNewLink)
			{
				int weaponMeshListLength = value.WeaponMeshListLength;
				int weaponAnimListLength = value.WeaponAnimListLength;
				int compNameListLength = value.CompNameListLength;
				for (int i = 0; i < weaponMeshListLength; i++)
				{
					loadCharacterPromises.Add(LoadMesh(roleId, modelId, value.WeaponMeshList(i), isWeapon: true, (i < compNameListLength) ? value.CompNameList(i) : "WeaponCase"));
				}
				for (int j = 0; j < weaponAnimListLength; j++)
				{
					loadCharacterPromises.Add(LoadAnim(roleId, modelId, value.WeaponAnimList(j), isWeapon: true, (j < compNameListLength) ? value.CompNameList(j) : "WeaponCase"));
				}
			}
			else if (roleId == 1105)
			{
				loadCharacterPromises.Add(LoadMesh(roleId, modelId, "/Game/Aki/Character/Weapon/Prop/Role/ZhezhiProp/EZhezhiMaobixiaoMd10011/Model/EZhezhiMaobixiaoMd10011.EZhezhiMaobixiaoMd10011", isWeapon: true));
				loadCharacterPromises.Add(LoadAnim(roleId, modelId, "/Game/Aki/Character/Weapon/Prop/Role/ZhezhiProp/EZhezhiMaobixiaoMd10011/BaseAnim/Maobi_CosPose.Maobi_CosPose", isWeapon: true));
			}
		}
		else if (battleLinkCharacter.HasValue)
		{
			BattleLinkCharacter value2 = battleLinkCharacter.Value;
			if (value2.NeedLoadMesh == 1)
			{
				Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
				int? num5;
				if (!roleConfig.HasValue)
				{
					num5 = null;
				}
				else
				{
					valueOrDefault = roleConfig.GetValueOrDefault();
					num5 = valueOrDefault.MeshId;
				}
				int? num6 = num5;
				if (num6 != 0)
				{
					SModelConfig? dataTableRowFromName2 = DataTableUtil.GetDataTableRowFromName<SModelConfig>(EDataTable.ModelConfig, num6.ToString());
					Nullable val4 = ((dataTableRowFromName2 != null) ? new Nullable(((FSoftObjectPtr)dataTableRowFromName2.网格体).GetAssetPathName()) : ((Nullable)null));
					Nullable val3 = val4;
					FName nAME_None = FName.NAME_None;
					if (!val3.HasValue || val3.GetValueOrDefault() != nAME_None)
					{
						loadCharacterPromises.Add(LoadMesh(roleId, modelId, val4.ToString()));
					}
				}
			}
			if (isNewLink)
			{
				throw new UnreachableException();
			}
			if (roleId == 1105)
			{
				loadCharacterPromises.Add(LoadMesh(roleId, modelId, "/Game/Aki/Character/Weapon/Prop/Role/ZhezhiProp/EZhezhiMaobixiaoMd10011/Model/EZhezhiMaobixiaoMd10011.EZhezhiMaobixiaoMd10011", isWeapon: true));
				loadCharacterPromises.Add(LoadAnim(roleId, modelId, "/Game/Aki/Character/Weapon/Prop/Role/ZhezhiProp/EZhezhiMaobixiaoMd10011/BaseAnim/Maobi_CosPose.Maobi_CosPose", isWeapon: true));
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "[BattleLink]找不到roleId的配置", new ReadOnlySpan<(string, object)>(("roleid", (object)roleId)));
		}
	}

	[AsyncStateMachine(typeof(_003CLoadMainBp_003Ed__44))]
	private UniTask LoadMainBp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMainBp_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMainBp_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadCharacterDataAsset_003Ed__45))]
	private UniTask LoadCharacterDataAsset(int roleId, int modelId, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCharacterDataAsset_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj.modelId = modelId;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCharacterDataAsset_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadAnim_003Ed__46))]
	private UniTask LoadAnim(int roleId, int? modelId, string path, bool isWeapon = false, string weaponKey = "WeaponCase")
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAnim_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj.modelId = modelId;
		obj.path = path;
		obj.isWeapon = isWeapon;
		obj.weaponKey = weaponKey;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAnim_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadRoleBp_003Ed__47))]
	private UniTask LoadRoleBp(int roleId, int? modelId, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRoleBp_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj.modelId = modelId;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRoleBp_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadSeq_003Ed__48))]
	private UniTask LoadSeq(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSeq_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSeq_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadMesh_003Ed__49))]
	private UniTask LoadMesh(int roleId, int? modelId, string path, bool isWeapon = false, string weaponKey = "WeaponCase")
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMesh_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj.modelId = modelId;
		obj.path = path;
		obj.isWeapon = isWeapon;
		obj.weaponKey = weaponKey;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMesh_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckSplitScreenRes()
	{
		if (!MainBp.HasValue)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[BattleLink]播放分屏时资源没准备好: MainBp", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!IsThreeRoleTeam && !IsTwoRoleTeam)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[BattleLink]非三人或双人队伍, 播放分屏检查seq失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (IsThreeRoleTeam && ThreeRoleSeq == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[BattleLink]播放分屏时资源没准备好: ThreeRoleSeq", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (IsTwoRoleTeam && TwoRoleSeq == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[BattleLink]播放分屏时资源没准备好: TwoRoleSeq", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private void InitMainBp()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (MainBp.HasValue)
		{
			InstanceId = CreatureModel.Instance.GetInstanceId();
			if (MainBp.IsT1)
			{
				BP_SplitScreen_C asT = MainBp.AsT1;
				asT.End();
				FHitResult val = new FHitResult();
				((AActor)asT).D_K2_SetActorLocation(new FVectorDouble(0.0, 0.0, -3000.0), false, ref val, false);
				((AActor)asT).SetActorHiddenInGame(true);
			}
			else
			{
				BP_SplitScreen_New_C asT2 = MainBp.AsT2;
				asT2.End();
				FHitResult val2 = new FHitResult();
				((AActor)asT2).D_K2_SetActorLocation(new FVectorDouble(0.0, 0.0, -3000.0), false, ref val2, false);
				((AActor)asT2).SetActorHiddenInGame(true);
			}
		}
	}

	public void ResetMainBp()
	{
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		if (!MainBp.HasValue)
		{
			return;
		}
		List<UChildActorComponent> list2;
		if (MainBp.IsT1)
		{
			BP_SplitScreen_C asT = MainBp.AsT1;
			asT.Reset();
			if (IsThreeRoleTeam)
			{
				asT.E_LinkPos_1 = 0f;
				asT.E_LinkPos_2 = 0.5f;
				asT.E_LinkPos_3 = 1f;
			}
			else
			{
				asT.E_LinkPos_1 = 1f;
				asT.E_LinkPos_2 = 0f;
			}
			int num = 2;
			List<UChildActorComponent> list = new List<UChildActorComponent>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<UChildActorComponent> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = asT.CharacterActor_1;
			num2++;
			span[num2] = asT.CharacterActor_2;
			list2 = list;
			if (IsThreeRoleTeam)
			{
				list2.Add(asT.CharacterActor_3);
			}
		}
		else
		{
			BP_SplitScreen_New_C asT2 = MainBp.AsT2;
			asT2.Reset();
			if (IsThreeRoleTeam)
			{
				asT2.E_LinkPos_1 = 0f;
				asT2.E_LinkPos_2 = 0.5f;
				asT2.E_LinkPos_3 = 1f;
			}
			else
			{
				asT2.E_LinkPos_1 = 1f;
				asT2.E_LinkPos_2 = 0f;
			}
			int num2 = 2;
			List<UChildActorComponent> list3 = new List<UChildActorComponent>(num2);
			CollectionsMarshal.SetCount(list3, num2);
			Span<UChildActorComponent> span = CollectionsMarshal.AsSpan(list3);
			int num = 0;
			span[num] = asT2.CharacterActor_1;
			num++;
			span[num] = asT2.CharacterActor_2;
			list2 = list3;
			if (IsThreeRoleTeam)
			{
				list2.Add(asT2.CharacterActor_3);
			}
		}
		for (int i = 0; i < list2.Count; i++)
		{
			if (i >= RoleIdList.Count)
			{
				continue;
			}
			int roleId = RoleIdList[i];
			int currentModelId = GetCurrentModelId(roleId);
			LinkRoleData linkRoleData = GetLinkRoleData(roleId, currentModelId);
			UClass val = linkRoleData?.SeqBpClass;
			UChildActorComponent val2 = list2[i];
			if (val2 != null)
			{
				val2.SetChildActorClass(TSubclassOf<AActor>.op_Implicit(val));
			}
			object obj;
			if (val2 == null)
			{
				obj = null;
			}
			else
			{
				AActor childActor = val2.ChildActor;
				obj = ((childActor != null) ? childActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass())) : null);
			}
			USkeletalMeshComponent val3 = (USkeletalMeshComponent)((obj is USkeletalMeshComponent) ? obj : null);
			if (val3 != null)
			{
				USkeletalMesh val4 = linkRoleData?.Mesh;
				if (val4 != null)
				{
					((USkinnedMeshComponent)val3).SetSkeletalMesh(val4, true);
				}
				Dictionary<string, USkeletalMesh> dictionary = linkRoleData?.WeaponMeshMap;
				if (dictionary != null)
				{
					foreach (KeyValuePair<string, USkeletalMesh> item in dictionary)
					{
						USkeletalMeshComponent val5 = null;
						object obj2;
						if (val2 == null)
						{
							obj2 = null;
						}
						else
						{
							AActor childActor2 = val2.ChildActor;
							obj2 = ((childActor2 != null) ? childActor2.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UMeshComponent.StaticClass())) : null);
						}
						TArray<UActorComponent> val6 = (TArray<UActorComponent>)obj2;
						if (val6 != null)
						{
							for (int j = 0; j < val6.Num(); j++)
							{
								UActorComponent val7 = val6.Get(j);
								USkeletalMeshComponent val8 = (USkeletalMeshComponent)(object)((val7 is USkeletalMeshComponent) ? val7 : null);
								if (val8 != null && ((UnrealUObject)val8).GetName() == item.Key)
								{
									val5 = val8;
									break;
								}
							}
						}
						if (val5 != null)
						{
							((USkinnedMeshComponent)val5).SetSkeletalMesh(item.Value, true);
							((USceneComponent)val5).SetVisibility(true, false);
							((UActorComponent)val5).SetActive(true, false);
						}
					}
				}
			}
			BP_SplitScreenCharacterData_C bP_SplitScreenCharacterData_C = linkRoleData?.DataAsset;
			if (bP_SplitScreenCharacterData_C != null)
			{
				SetMainBpProp(i, roleId, bP_SplitScreenCharacterData_C);
			}
		}
	}

	private void SetMainBpProp(int index, int roleId, BP_SplitScreenCharacterData_C dataAsset)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (!MainBp.HasValue)
		{
			return;
		}
		if (MainBp.IsT1)
		{
			BP_SplitScreen_C asT = MainBp.AsT1;
			switch (index)
			{
			case 0:
				asT.PointLight1_Location = dataAsset.PointLight_Location;
				asT.PointLight1_ToonLightColor = dataAsset.PointLight_Color;
				asT.EyeLightSimulation_Color1 = dataAsset.EyeLightSimulation_Color;
				break;
			case 1:
				asT.PointLight2_Location = dataAsset.PointLight_Location;
				asT.PointLight2_ToonLightColor = dataAsset.PointLight_Color;
				asT.EyeLightSimulation_Color2 = dataAsset.EyeLightSimulation_Color;
				break;
			case 2:
				asT.PointLight3_Location = dataAsset.PointLight_Location;
				asT.PointLight3_ToonLightColor = dataAsset.PointLight_Color;
				asT.EyeLightSimulation_Color3 = dataAsset.EyeLightSimulation_Color;
				break;
			}
			return;
		}
		BP_SplitScreen_New_C asT2 = MainBp.AsT2;
		switch (index)
		{
		case 0:
			asT2.PointLight1_Location = dataAsset.PointLight_Location;
			asT2.PointLight1_ToonLightColor = dataAsset.PointLight_Color;
			asT2.EyeLightSimulation_Color1 = dataAsset.EyeLightSimulation_Color;
			asT2.LightYaw1 = dataAsset.LightYaw;
			asT2.FaceLightYaw1 = dataAsset.FaceLightYaw;
			asT2.RoleId1 = roleId;
			break;
		case 1:
			asT2.PointLight2_Location = dataAsset.PointLight_Location;
			asT2.PointLight2_ToonLightColor = dataAsset.PointLight_Color;
			asT2.EyeLightSimulation_Color2 = dataAsset.EyeLightSimulation_Color;
			asT2.LightYaw2 = dataAsset.LightYaw;
			asT2.FaceLightYaw2 = dataAsset.FaceLightYaw;
			asT2.RoleId2 = roleId;
			break;
		case 2:
			asT2.PointLight3_Location = dataAsset.PointLight_Location;
			asT2.PointLight3_ToonLightColor = dataAsset.PointLight_Color;
			asT2.EyeLightSimulation_Color3 = dataAsset.EyeLightSimulation_Color;
			asT2.LightYaw3 = dataAsset.LightYaw;
			asT2.FaceLightYaw3 = dataAsset.FaceLightYaw;
			asT2.RoleId3 = roleId;
			break;
		}
	}

	private void SetRoleAnim(int roleId, UChildActorComponent childActorComp, bool isPreload)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		AActor childActor = childActorComp.ChildActor;
		if (!((UnrealObject)childActor).IsValid())
		{
			return;
		}
		UActorComponent componentByClass = childActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		USkeletalMeshComponent val = (USkeletalMeshComponent)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
		if (val == null)
		{
			return;
		}
		UAnimInstance val2 = val.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE) ?? val.GetAnimInstance();
		int currentModelId = GetCurrentModelId(roleId);
		LinkRoleData linkRoleData = GetLinkRoleData(roleId, currentModelId);
		if (isPreload)
		{
			UAnimSequence val3 = linkRoleData?.Anim;
			UAnimMontage val4 = ((val2 != null) ? val2.PlaySlotAnimationAsDynamicMontage((UAnimSequenceBase)(object)val3, SequenceDefine.ABP_Seq_Slot_Name, 0f, 0f, 1f, 1, -1f, 0f, true) : null);
			if (val4 != null)
			{
				if (val2 != null)
				{
					val2.Montage_Pause(val4);
				}
				if (linkRoleData != null)
				{
					linkRoleData.Montage = val4;
				}
			}
			return;
		}
		UAnimMontage val5 = linkRoleData?.Montage;
		if (val5 != null)
		{
			if (val2 != null)
			{
				val2.Montage_Resume(val5);
			}
			linkRoleData.Montage = null;
		}
		Dictionary<string, UAnimSequence> dictionary = linkRoleData?.WeaponAnimMap;
		if (dictionary == null)
		{
			return;
		}
		foreach (var (text2, val7) in dictionary)
		{
			USkeletalMeshComponent val8 = null;
			TArray<UActorComponent> val9 = childActor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UMeshComponent.StaticClass()));
			for (int i = 0; i < val9.Num(); i++)
			{
				UActorComponent val10 = val9.Get(i);
				USkeletalMeshComponent val11 = (USkeletalMeshComponent)(object)((val10 is USkeletalMeshComponent) ? val10 : null);
				if (val11 != null && ((UnrealUObject)val11).GetName() == text2)
				{
					val8 = val11;
					break;
				}
			}
			if (val8 != null)
			{
				val8.PlayAnimation((UAnimationAsset)(object)val7, false);
			}
		}
	}

	private bool IsRoleMorphing(int roleId)
	{
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			if (roleId == RoleConfig.Instance.GetBaseRoleId(teamItem.GetConfigId))
			{
				EntityHandle? entityHandle = teamItem.EntityHandle;
				object obj;
				if (entityHandle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterMorphComponent>() : null);
				}
				return ((CharacterMorphComponent)obj)?.IsMorphing() ?? false;
			}
		}
		return false;
	}

	public void PlayRoleAnim(bool isPreload = false)
	{
		if (!MainBp.HasValue)
		{
			return;
		}
		if (MainBp.IsT1)
		{
			BP_SplitScreen_C asT = MainBp.AsT1;
			SetRoleAnim(RoleIdList[0], asT.CharacterActor_1, isPreload);
			SetRoleAnim(RoleIdList[1], asT.CharacterActor_2, isPreload);
			if (IsThreeRoleTeam)
			{
				SetRoleAnim(RoleIdList[2], asT.CharacterActor_3, isPreload);
			}
		}
		else
		{
			BP_SplitScreen_New_C asT2 = MainBp.AsT2;
			SetRoleAnim(RoleIdList[0], asT2.CharacterActor_1, isPreload);
			SetRoleAnim(RoleIdList[1], asT2.CharacterActor_2, isPreload);
			if (IsThreeRoleTeam)
			{
				SetRoleAnim(RoleIdList[2], asT2.CharacterActor_3, isPreload);
			}
		}
	}

	public void PlayRoleLinkAudio()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = DreamLinkConfig.Instance.GetActivityConfig(102600001);
		if (!activityConfig.HasValue)
		{
			return;
		}
		RogueWhiteCat valueOrDefault = activityConfig.GetValueOrDefault();
		int firstWhiteCatDungeonId = valueOrDefault.FirstWhiteCatDungeonId;
		if (IsThreeRoleTeam && InstanceId == firstWhiteCatDungeonId)
		{
			bool flag = true;
			int[] array = valueOrDefault.PlotRoleLinkTeam();
			foreach (int roleId in RoleIdList)
			{
				flag = flag && Array.IndexOf(array, roleId) >= 0;
			}
			if (flag)
			{
				string plotRoleLinkAudio = valueOrDefault.PlotRoleLinkAudio;
				AudioSystem.Instance.PostEvent(plotRoleLinkAudio);
				return;
			}
		}
		PlayCurrentRoleLinkAudio();
	}

	private void PlayCurrentRoleLinkAudio()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerRoleId < 0)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)43, "[BattleLink]播放Link语音时获取当前角色失败", new ReadOnlySpan<(string, object)>(("RoleId", (object)PlayerRoleId)));
			return;
		}
		int roleId = ((OneRoleTeammateRoleId != 0) ? OneRoleTeammateRoleId : PlayerRoleId);
		GetRoleConfig(roleId, out var linkConfig, out var battleLinkCharacter, checkMorph: true);
		if (!linkConfig.HasValue && !battleLinkCharacter.HasValue)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)43, "[BattleLink]播放Link语音时获取当前角色配置失败", new ReadOnlySpan<(string, object)>(("RoleId", (object)PlayerRoleId)));
			return;
		}
		string roleLinkAudio;
		if (!linkConfig.HasValue)
		{
			BattleLinkCharacter value = battleLinkCharacter.Value;
			roleLinkAudio = value.RoleLinkAudio;
		}
		else
		{
			LinkCharacter value2 = linkConfig.Value;
			roleLinkAudio = value2.RoleLinkAudio;
		}
		string text = roleLinkAudio;
		AudioSystem.Instance.PostEvent(text);
	}

	public void InitBeforeStart()
	{
		if (MainBp.HasValue && MainBp.IsT2)
		{
			BP_SplitScreen_New_C asT = MainBp.AsT2;
			if (IsThreeRoleTeam)
			{
				asT.IsThree = true;
				asT.Width = 38f;
			}
			else
			{
				asT.IsThree = false;
				asT.Width = 28f;
			}
		}
	}

	public OneOf<BP_SplitScreen_C, BP_SplitScreen_New_C> GetSplitScreenMainBp()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return MainBp;
	}

	public ULevelSequence? GetSplitScreenSeq()
	{
		if (IsThreeRoleTeam)
		{
			return ThreeRoleSeq;
		}
		if (IsTwoRoleTeam)
		{
			return TwoRoleSeq;
		}
		return null;
	}

	public int GetLinkDuration()
	{
		if (LinkDuration.HasValue)
		{
			return LinkDuration.Value;
		}
		LinkDuration = ConfigCommonParamById.GetIntConfig("LinkPrepareDuration").Value;
		return LinkDuration.Value;
	}

	public bool CheckInBattleLink()
	{
		if (!CheckInNewBattleLink() && !CheckInDreamLink())
		{
			return CheckInSpecialBattleLink();
		}
		return true;
	}

	public bool CheckInNewBattleLink()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (NewLinkGmTest && PreloadConfigId == 0)
		{
			return true;
		}
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
		InstanceDungeon val;
		if (config.HasValue)
		{
			val = config.GetValueOrDefault();
			if (val.InstSubType == 0)
			{
				goto IL_0095;
			}
		}
		if (linkParam.HasValue)
		{
			LinkParam value = linkParam.Value;
			int[] array = value.InstSubTypeList();
			val = config.Value;
			if (Array.IndexOf(array, val.InstSubType) >= 0)
			{
				return true;
			}
		}
		goto IL_0095;
		IL_0095:
		return false;
	}

	public bool CheckInDreamLink()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 23)
			{
				return true;
			}
		}
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("LinkInstanceIds");
		if (intArrayConfig != null)
		{
			for (int i = 0; i < intArrayConfig.Count; i++)
			{
				if (intArrayConfig[i] == instanceId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckInSpecialBattleLink()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (NewLinkGmTest && PreloadConfigId != 0)
		{
			return true;
		}
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
		InstanceDungeon val;
		if (config.HasValue)
		{
			val = config.GetValueOrDefault();
			if (val.Id == 0)
			{
				goto IL_0095;
			}
		}
		if (linkParam.HasValue)
		{
			LinkParam value = linkParam.Value;
			int[] array = value.InstIdList();
			val = config.Value;
			if (Array.IndexOf(array, val.Id) >= 0)
			{
				return true;
			}
		}
		goto IL_0095;
		IL_0095:
		return false;
	}

	public string GetSpecialLinkEnergyButton()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		Nullable linkParam = BattleLinkConfig.Instance.GetLinkParam(1);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.Id != 0 && linkParam.HasValue)
			{
				LinkParam valueOrDefault = linkParam.GetValueOrDefault();
				int[] array = valueOrDefault.InstIdList();
				value = config.Value;
				if (Array.IndexOf(array, value.Id) >= 0)
				{
					Dictionary<int, string> dictionary = valueOrDefault.LinkEnergyButtonMap();
					value = config.Value;
					return dictionary.GetValueOrDefault(value.Id) ?? string.Empty;
				}
			}
		}
		return string.Empty;
	}

	public bool IsNewLinkGmTest()
	{
		return NewLinkGmTest;
	}

	public void SetNewLinkGmTest(bool isGmTest)
	{
		NewLinkGmTest = isGmTest;
	}

	public ELinkStatus GetLinkStatus()
	{
		return LinkStatus;
	}

	public bool CanUseLinkSkill(int? entityId = null)
	{
		if (LinkStatus != ELinkStatus.Ready && LinkStatus != ELinkStatus.Link)
		{
			return false;
		}
		if (IsLinkSkillInCd)
		{
			return false;
		}
		int? num = entityId ?? ((ObjectBase)(SceneTeamModel.Instance.GetCurrentEntity?.Entity?)).Id;
		if (num.HasValue && !HasLinkEntityId(num.Value))
		{
			return true;
		}
		return false;
	}

	public void ResetLinkSkillStatus()
	{
		SetLinkSkillInCd(isInCd: false);
		LinkEntityIds = null;
	}

	public void UpdateLinkStatus(ELinkStatus status, double? param = null)
	{
		LinkStatus = status;
		SetLinkSkillInCd(isInCd: false);
		switch (status)
		{
		case ELinkStatus.None:
			LinkEntityIds = null;
			BattleLinkController.Instance.StopLink();
			BattleLinkController.Instance.SetMessageId(null);
			break;
		case ELinkStatus.Ready:
			LinkEntityIds = null;
			break;
		case ELinkStatus.Link:
		{
			double startTime = param ?? Time.Instance.Now;
			BattleLinkController.Instance.StartLink(startTime);
			break;
		}
		case ELinkStatus.Explosion:
			BattleLinkController.Instance.StartLinkExplosion();
			break;
		}
		EventSystem.Instance.Emit(EEventName.OnBattleLinkStatusChanged, status);
	}

	public void HandleLinkingStateNotify(LinkingStateNotify notify)
	{
		BattleLinkController.Instance.SetMessageId(notify.ContextId);
		if (notify.Step == 0)
		{
			UpdateLinkStatus(ELinkStatus.Ready);
		}
		else if (IsThreeRoleTeam || IsTwoRoleTeam)
		{
			if ((IsThreeRoleTeam && notify.Step < 3) || (IsTwoRoleTeam && notify.Step < 2))
			{
				UpdateLinkStatus(ELinkStatus.Link, notify.TimeStamp);
			}
			else
			{
				UpdateLinkStatus(ELinkStatus.Explosion);
			}
		}
		else
		{
			UpdateLinkStatus(ELinkStatus.None);
		}
	}

	public void HandleLinkExitNotify(LinkExitNotify notify)
	{
		UpdateLinkStatus(ELinkStatus.None);
	}

	public void AddLinkEntityId(int entityId)
	{
		if (LinkEntityIds == null)
		{
			LinkEntityIds = new List<int>();
		}
		if (!LinkEntityIds.Contains(entityId))
		{
			LinkEntityIds.Add(entityId);
		}
		SetLinkSkillInCd(isInCd: true);
	}

	public bool HasLinkEntityId(int entityId)
	{
		List<int>? linkEntityIds = LinkEntityIds;
		if (linkEntityIds != null && linkEntityIds.Contains(entityId))
		{
			return true;
		}
		return false;
	}

	public void SetLinkSkillInCd(bool isInCd)
	{
		if (IsLinkSkillInCd != isInCd)
		{
			IsLinkSkillInCd = isInCd;
			BattleLinkController.Instance.SetPlayerUltraSkillEnable(!isInCd);
		}
	}

	public void HandleNewLinkStateNotify(NewLinkNotify notify, CombatCommon? combatCommon)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		ENewLinkStatus eNewLinkStatus = (ENewLinkStatus)notify.Current;
		if (NewLinkStatus == ENewLinkStatus.Burst && eNewLinkStatus != ENewLinkStatus.Burst)
		{
			BattleLinkController.Instance.OnExitLinkBurst();
		}
		NewLinkStatus = eNewLinkStatus;
		NewLinkId = notify.LinkId;
	}

	public ENewLinkStatus GetNewLinkStatus()
	{
		return NewLinkStatus;
	}

	public Nullable GetLinkConfig()
	{
		return BattleLinkConfig.Instance.GetLinkDataConfig(NewLinkId);
	}

	private void GetRoleConfig(int roleId, out Nullable linkConfig, out Nullable battleLinkCharacter, bool checkMorph = false)
	{
		if (CheckInNewBattleLink() || CheckInSpecialBattleLink())
		{
			int id = ModelIdMap?.GetValueOrDefault(roleId) ?? 0;
			if (checkMorph)
			{
				id = GetCurrentModelId(roleId);
			}
			linkConfig = BattleLinkConfig.Instance.GetRoleConfig(id);
			battleLinkCharacter = null;
		}
		else
		{
			linkConfig = null;
			battleLinkCharacter = DreamLinkConfig.Instance.GetRoleConfig(roleId);
		}
	}

	private Nullable GetMorphRoleConfig(int roleId)
	{
		int id = MorphModelIdMap?.GetValueOrDefault(roleId) ?? 0;
		return BattleLinkConfig.Instance.GetRoleConfig(id);
	}

	private LinkRoleData? GetLinkRoleData(int roleId, int? modelId = null)
	{
		if (modelId.HasValue && modelId != 0 && (MorphModelIdMap?.GetValueOrDefault(roleId) ?? 0) == modelId)
		{
			return LinkRoleMorphDataMap?.GetValueOrDefault(roleId)?.LinkRoleData;
		}
		return LinkRoleDataMap?.GetValueOrDefault(roleId);
	}

	private int GetCurrentModelId(int roleId)
	{
		Dictionary<int, int>? morphModelIdMap = MorphModelIdMap;
		if (morphModelIdMap != null && morphModelIdMap.ContainsKey(roleId) && IsRoleMorphing(roleId))
		{
			return MorphModelIdMap[roleId];
		}
		return ModelIdMap?.GetValueOrDefault(roleId) ?? 0;
	}

	public static BattleLinkModel GetOrCreateInstance()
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
		_Instance = new BattleLinkModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleLinkModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
