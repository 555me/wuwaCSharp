using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

public class FightDebugUtil : IStaticVariableResetter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public ECharacterLoadType loadType;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_1
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CLoadSkillFightDtDebug_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass12_1 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass12_1 obj = _003C_003E4__this;
				try
				{
					try
					{
						Awaiter val2;
						if (num != 0)
						{
							UniTask val = LoadSkillFightDtNewPreload(obj.entity, obj.CS_0024_003C_003E8__locals1.loadType);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoadSkillFightDtDebug_003Eb__0_003Ed>(ref val2, ref this);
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
					catch (Exception ex)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("entityId", ((ObjectBase)obj.entity).Id);
						buffer[1] = ("loadType", obj.CS_0024_003C_003E8__locals1.loadType);
						buffer[2] = ("error", ex);
						buffer[3] = ("stack", ex.StackTrace ?? "no stack");
						instance.Error((ELogModule)35, (ELogAuthor)36, "加载技能DT失败", (ReadOnlySpan<(string, object)>)buffer);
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

		public Entity entity;

		public _003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals1;

		[AsyncStateMachine(typeof(_003C_003CLoadSkillFightDtDebug_003Eb__0_003Ed))]
		internal UniTask _003CLoadSkillFightDtDebug_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoadSkillFightDtDebug_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoadSkillFightDtDebug_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CLoadFightDtDebug_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass14_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass14_0 obj = _003C_003E4__this;
				try
				{
					try
					{
						Awaiter val2;
						if (num != 0)
						{
							UniTask val = LoadFightDtNewPreload(obj.entity);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoadFightDtDebug_003Eb__0_003Ed>(ref val2, ref this);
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
					catch (Exception ex)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("entityId", ((ObjectBase)obj.entity).Id);
						buffer[1] = ("error", ex);
						buffer[2] = ("stack", ex.StackTrace ?? "no stack");
						instance.Error((ELogModule)35, (ELogAuthor)17, "加载战斗DT失败", (ReadOnlySpan<(string, object)>)buffer);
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

		public Entity entity;

		[AsyncStateMachine(typeof(_003C_003CLoadFightDtDebug_003Eb__0_003Ed))]
		internal UniTask _003CLoadFightDtDebug_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoadFightDtDebug_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoadFightDtDebug_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCharacterFightDtNewPreload_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Entity entity;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = LoadFightDtNewPreload(entity);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadCharacterFightDtNewPreload_003Ed__15>(ref val2, ref this);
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
	private struct _003CLoadFightDtNewPreload_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Entity entity;

		private int _003CentityId_003E5__2;

		private BaseSkillComponent _003CskillComp_003E5__3;

		private CharacterSkillCdComponent _003CskillCdComp_003E5__4;

		private CharacterSkillTriggerComponent _003CskillTriggerComp_003E5__5;

		private EntityAssetElement _003CentityAssetElement_003E5__6;

		private SCharacterFightInfo _003CfightInfo_003E5__7;

		private List<ECharacterLoadType> _003CdebugSkillLoadTypes_003E5__8;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0414: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num == 0)
				{
					goto IL_005b;
				}
				_003CentityId_003E5__2 = ((ObjectBase)entity).Id;
				if (!LoadedEntityIdsForDebug.Contains(_003CentityId_003E5__2) && !LoadingEntityIdsForDebug.Contains(_003CentityId_003E5__2))
				{
					LoadingEntityIdsForDebug.Add(_003CentityId_003E5__2);
					goto IL_005b;
				}
				goto end_IL_0007;
				IL_005b:
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0339;
					}
					CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
					_003CskillComp_003E5__3 = entity.GetComponent<BaseSkillComponent>();
					_003CskillCdComp_003E5__4 = entity.GetComponent<CharacterSkillCdComponent>();
					_003CskillTriggerComp_003E5__5 = entity.GetComponent<CharacterSkillTriggerComponent>();
					BaseActorComponent component2 = entity.GetComponent<BaseActorComponent>();
					_003CentityAssetElement_003E5__6 = PreloadModelNew.Instance.GetEntityAssetElement(component.GetCreatureDataId());
					if (_003CentityAssetElement_003E5__6 != null)
					{
						UClassStackOnlyPtr val2 = ((UnrealUObject)component2.Owner).GetClass();
						TSoftClassPtr<UObject> val3 = UKismetSystemLibrary.Conv_ClassToSoftClassReference(ref val2);
						string characterResourcePath = UKismetSystemLibrary.Conv_SoftClassReferenceToString(ref val3);
						_003CfightInfo_003E5__7 = WorldConfig.Instance.GetCharacterFightInfo(characterResourcePath);
						if (!((UnrealScriptStructProxy)(object)_003CfightInfo_003E5__7 == (UnrealScriptStructProxy)null))
						{
							_003CdebugSkillLoadTypes_003E5__8 = new List<ECharacterLoadType>();
							for (int i = 0; i < _003CfightInfo_003E5__7.SkillDataTableMap.Num(); i++)
							{
								_003CdebugSkillLoadTypes_003E5__8.Add(TEnumAsByte<ECharacterLoadType>.op_Implicit(_003CfightInfo_003E5__7.SkillDataTableMap.GetKey(i)));
							}
							_003CskillComp_003E5__3.SetDebugFightDataTable(EFightDataTableKind.Skill, ECharacterLoadType.通用, _003CskillComp_003E5__3.GetFightDataTable(EFightDataTableKind.Skill));
							_003CskillComp_003E5__3.ClearFightDataTables(EFightDataTableKind.Skill, EFightDataTableSourceType.Extra);
							_003CskillComp_003E5__3.ClearFightDataTables(EFightDataTableKind.Bullet, EFightDataTableSourceType.Extra);
							_003CskillComp_003E5__3.ClearFightDataTables(EFightDataTableKind.HitEffect, EFightDataTableSourceType.Extra);
							Enumerator<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>> enumerator = _003CfightInfo_003E5__7.SkillDataTableMap.GetEnumerator();
							try
							{
								TSoftObjectPtr<UDataTable> val9 = default;
								while (enumerator.MoveNext())
								{
									var (val6, val7) = enumerator.Current;
									string text = ((FSoftObjectPtr)val7).ToAssetPathName();
									if (!string.IsNullOrEmpty(text) && text != "None")
									{
										UDataTable val8 = ResourceSystem.Instance.Load<UDataTable>(text, "js_undefined");
										if (val8 != null)
										{
											_003CskillComp_003E5__3.AddFightDataTable(EFightDataTableKind.Skill, val8, EFightDataTableSourceType.Extra);
										}
										_003CskillComp_003E5__3.SetDebugFightDataTable(EFightDataTableKind.Skill, TEnumAsByte<ECharacterLoadType>.op_Implicit(val6), val8);
									}
									if (!_003CfightInfo_003E5__7.HitEffectTableMap.TryGetValue(val6, ref val9))
									{
										continue;
									}
									string text2 = ((val9 != null) ? ((FSoftObjectPtr)val9).ToAssetPathName() : null);
									if (text2 != null && text2.Length > 0 && text2 != "None")
									{
										UDataTable val10 = ResourceSystem.Instance.Load<UDataTable>(text2, "js_undefined");
										if (val10 != null)
										{
											_003CskillComp_003E5__3.AddFightDataTable(EFightDataTableKind.HitEffect, val10, EFightDataTableSourceType.Extra);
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
							GameModePromise gameModePromise = new GameModePromise();
							PreloadControllerNew.Instance.LoadAssetAsync(_003CentityAssetElement_003E5__6.MainAsset, _003CentityAssetElement_003E5__6.LoadPriority, checkLoadDependencies: false, gameModePromise);
							val = gameModePromise.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadFightDtNewPreload_003Ed__16>(ref val, ref this);
								return;
							}
							goto IL_0339;
						}
					}
					goto end_IL_005b;
					IL_0339:
					val.GetResult();
					HashSet<int>.Enumerator enumerator2 = new HashSet<int>(_003CskillComp_003E5__3.GetAllSkillId(EFightDataTableSourceType.Extra)).GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							int current = enumerator2.Current;
							PreloadControllerNew.Instance.RemoveSkill(_003CentityAssetElement_003E5__6, current);
							PreloadControllerNew.Instance.CollectAllSkillAssetsBySkillIdForDebug(_003CentityAssetElement_003E5__6, current, _003CdebugSkillLoadTypes_003E5__8);
							SSkillInfo skillInfo = _003CskillComp_003E5__3.GetSkillInfo(current);
							if ((UnrealScriptStructProxy)(object)skillInfo != (UnrealScriptStructProxy)null)
							{
								_003CskillComp_003E5__3.GiveSkillDebug(current);
								_003CskillTriggerComp_003E5__5?.AddSkillTriggerDebug(current, skillInfo);
								_003CskillCdComp_003E5__4?.InitSkillCdBySkillInfo(current, skillInfo);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					Enumerator<TEnumAsByte<ECharacterLoadType>, TSoftObjectPtr<UDataTable>> enumerator3 = _003CfightInfo_003E5__7.BulletDataTableMap.Values.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							string text3 = ((FSoftObjectPtr)enumerator3.Current).ToAssetPathName();
							if (string.IsNullOrEmpty(text3) || !(text3 != "None"))
							{
								continue;
							}
							UDataTable val11 = ResourceSystem.Instance.Load<UDataTable>(text3, "js_undefined");
							if (val11 == null)
							{
								continue;
							}
							_003CskillComp_003E5__3.AddFightDataTable(EFightDataTableKind.Bullet, val11, EFightDataTableSourceType.Extra);
							List<string> list = new List<string>();
							DataTableUtil.GetDataTableAllRowNamesFromTable(val11, list);
							List<string>.Enumerator enumerator4 = list.GetEnumerator();
							try
							{
								while (enumerator4.MoveNext())
								{
									long bulletId = long.Parse(enumerator4.Current);
									PreloadControllerNew.Instance.CollectAssetByBulletId(_003CentityAssetElement_003E5__6, bulletId);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
						}
					}
					LoadedEntityIdsForDebug.Add(_003CentityId_003E5__2);
					_003CskillComp_003E5__3 = null;
					_003CskillCdComp_003E5__4 = null;
					_003CskillTriggerComp_003E5__5 = null;
					_003CentityAssetElement_003E5__6 = null;
					_003CfightInfo_003E5__7 = null;
					_003CdebugSkillLoadTypes_003E5__8 = null;
					end_IL_005b:;
				}
				finally
				{
					if (num < 0)
					{
						LoadingEntityIdsForDebug.Remove(_003CentityId_003E5__2);
					}
				}
				end_IL_0007:;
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
	private struct _003CLoadSkillFightDtNewPreload_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Entity entity;

		public ECharacterLoadType loadType;

		private int _003CentityId_003E5__2;

		private BaseSkillComponent _003CskillComp_003E5__3;

		private CharacterSkillCdComponent _003CskillCdComp_003E5__4;

		private CharacterSkillTriggerComponent _003CskillTriggerComp_003E5__5;

		private EntityAssetElement _003CentityAssetElement_003E5__6;

		private HashSet<int> _003CskillIds_003E5__7;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_051e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0523: Unknown result type (might be due to invalid IL or missing references)
			//IL_052b: Unknown result type (might be due to invalid IL or missing references)
			//IL_067e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0683: Unknown result type (might be due to invalid IL or missing references)
			//IL_068b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05be: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0640: Unknown result type (might be due to invalid IL or missing references)
			//IL_0645: Unknown result type (might be due to invalid IL or missing references)
			//IL_0649: Unknown result type (might be due to invalid IL or missing references)
			//IL_064e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0663: Unknown result type (might be due to invalid IL or missing references)
			//IL_0665: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0503: Unknown result type (might be due to invalid IL or missing references)
			//IL_0505: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0045;
				}
				_003CentityId_003E5__2 = ((ObjectBase)entity).Id;
				if (!LoadingSkillEntityIdsForDebug.Contains(_003CentityId_003E5__2))
				{
					LoadingSkillEntityIdsForDebug.Add(_003CentityId_003E5__2);
					goto IL_0045;
				}
				goto end_IL_0007;
				IL_0045:
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_053a;
					}
					Awaiter val2;
					if (num == 1)
					{
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_069a;
					}
					CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
					_003CskillComp_003E5__3 = entity.GetComponent<BaseSkillComponent>();
					_003CskillCdComp_003E5__4 = entity.GetComponent<CharacterSkillCdComponent>();
					_003CskillTriggerComp_003E5__5 = entity.GetComponent<CharacterSkillTriggerComponent>();
					RolePreloadComponent component2 = entity.GetComponent<RolePreloadComponent>();
					BaseActorComponent component3 = entity.GetComponent<BaseActorComponent>();
					_003CentityAssetElement_003E5__6 = PreloadModelNew.Instance.GetEntityAssetElement(component.GetCreatureDataId());
					HashSet<int>.Enumerator enumerator;
					if (_003CentityAssetElement_003E5__6 != null)
					{
						UClassStackOnlyPtr val3 = ((UnrealUObject)component3.Owner).GetClass();
						TSoftClassPtr<UObject> val4 = UKismetSystemLibrary.Conv_ClassToSoftClassReference(ref val3);
						string characterResourcePath = UKismetSystemLibrary.Conv_SoftClassReferenceToString(ref val4);
						SCharacterFightInfo characterFightInfo = WorldConfig.Instance.GetCharacterFightInfo(characterResourcePath);
						if (!((UnrealScriptStructProxy)(object)characterFightInfo == (UnrealScriptStructProxy)null))
						{
							HashSet<int> hashSet = new HashSet<int>(_003CskillComp_003E5__3.GetAllSkillId());
							HashSet<long> hashSet2 = new HashSet<long>(_003CskillComp_003E5__3.GetAllBulletId());
							enumerator = hashSet.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current = enumerator.Current;
									component2?.RemoveSkill(current);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							HashSet<long>.Enumerator enumerator2 = hashSet2.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									long current2 = enumerator2.Current;
									component2?.RemoveBullet(current2);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
							}
							_003CskillComp_003E5__3.ClearFightDataTables(EFightDataTableKind.Skill, EFightDataTableSourceType.Extra);
							_003CskillComp_003E5__3.ClearFightDataTables(EFightDataTableKind.Bullet, EFightDataTableSourceType.Extra);
							_003CskillComp_003E5__3.ClearFightDataTables(EFightDataTableKind.HitEffect, EFightDataTableSourceType.Extra);
							_003CskillIds_003E5__7 = new HashSet<int>();
							HashSet<long> hashSet3 = new HashSet<long>();
							object obj;
							if (loadType != ECharacterLoadType.通用)
							{
								TSoftObjectPtr<UDataTable> val5 = characterFightInfo.SkillDataTableMap.Get(TEnumAsByte<ECharacterLoadType>.op_Implicit(loadType));
								obj = ((val5 != null) ? ((FSoftObjectPtr)val5).ToAssetPathName() : null);
							}
							else
							{
								obj = ((FSoftObjectPtr)characterFightInfo.SkillDataTable).ToAssetPathName();
							}
							string text = (string)obj;
							if (!string.IsNullOrEmpty(text) && text != "None")
							{
								UDataTable val6 = ResourceSystem.Instance.Load<UDataTable>(text, "js_undefined");
								if (val6 != null)
								{
									_003CskillComp_003E5__3.AddFightDataTable(EFightDataTableKind.Skill, val6, EFightDataTableSourceType.Extra);
									_003CskillComp_003E5__3.SetDebugFightDataTable(EFightDataTableKind.Skill, loadType, val6);
									List<string> list = new List<string>();
									DataTableUtil.GetDataTableAllRowNamesFromTable(val6, list);
									List<string>.Enumerator enumerator3 = list.GetEnumerator();
									try
									{
										while (enumerator3.MoveNext())
										{
											if (int.TryParse(enumerator3.Current, out var result))
											{
												_003CskillIds_003E5__7.Add(result);
											}
										}
									}
									finally
									{
										if (num < 0)
										{
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
										}
									}
								}
							}
							else
							{
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("entityId", _003CentityId_003E5__2);
								buffer[1] = ("loadType", loadType);
								instance.Warn((ELogModule)35, (ELogAuthor)36, "【debug】找不到指定类型技能DT", (ReadOnlySpan<(string, object)>)buffer);
							}
							string text2 = null;
							TSoftObjectPtr<UDataTable> val7 = default;
							if (loadType == ECharacterLoadType.通用)
							{
								text2 = ((FSoftObjectPtr)characterFightInfo.HitEffectTable).ToAssetPathName();
							}
							else if (characterFightInfo.HitEffectTableMap.TryGetValue(TEnumAsByte<ECharacterLoadType>.op_Implicit(loadType), ref val7))
							{
								text2 = ((FSoftObjectPtr)val7).ToAssetPathName();
							}
							if (!string.IsNullOrEmpty(text2) && text2 != "None")
							{
								UDataTable data = ResourceSystem.Instance.Load<UDataTable>(text2, "js_undefined");
								_003CskillComp_003E5__3.AddFightDataTable(EFightDataTableKind.HitEffect, data, EFightDataTableSourceType.Extra);
							}
							string text3 = null;
							TSoftObjectPtr<UDataTable> val8 = default;
							if (loadType == ECharacterLoadType.通用)
							{
								text3 = ((FSoftObjectPtr)characterFightInfo.BulletDataTable).ToAssetPathName();
							}
							else if (characterFightInfo.BulletDataTableMap.TryGetValue(TEnumAsByte<ECharacterLoadType>.op_Implicit(loadType), ref val8))
							{
								text3 = ((FSoftObjectPtr)val8).ToAssetPathName();
							}
							if (!string.IsNullOrEmpty(text3) && text3 != "None")
							{
								UDataTable val9 = ResourceSystem.Instance.Load<UDataTable>(text3, "js_undefined");
								if (val9 != null)
								{
									_003CskillComp_003E5__3.AddFightDataTable(EFightDataTableKind.Bullet, val9, EFightDataTableSourceType.Extra);
									List<string> list2 = new List<string>();
									DataTableUtil.GetDataTableAllRowNamesFromTable(val9, list2);
									List<string>.Enumerator enumerator3 = list2.GetEnumerator();
									try
									{
										while (enumerator3.MoveNext())
										{
											string current3 = enumerator3.Current;
											hashSet3.Add(long.Parse(current3));
										}
									}
									finally
									{
										if (num < 0)
										{
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
										}
									}
								}
							}
							enumerator2 = hashSet3.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									long current4 = enumerator2.Current;
									component2?.QueueBulletLoadDebug(current4);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
							}
							GameModePromise gameModePromise = new GameModePromise();
							PreloadControllerNew.Instance.LoadAssetAsync(_003CentityAssetElement_003E5__6.MainAsset, _003CentityAssetElement_003E5__6.LoadPriority, checkLoadDependencies: false, gameModePromise);
							val = gameModePromise.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadSkillFightDtNewPreload_003Ed__13>(ref val, ref this);
								return;
							}
							goto IL_053a;
						}
					}
					goto end_IL_0045;
					IL_069a:
					val2.GetResult();
					_003CskillComp_003E5__3 = null;
					_003CskillCdComp_003E5__4 = null;
					_003CskillTriggerComp_003E5__5 = null;
					_003CentityAssetElement_003E5__6 = null;
					_003CskillIds_003E5__7 = null;
					goto end_IL_0045;
					IL_053a:
					val.GetResult();
					List<UniTask> list3 = new List<UniTask>();
					enumerator = _003CskillIds_003E5__7.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current5 = enumerator.Current;
							PreloadControllerNew.Instance.RemoveSkill(_003CentityAssetElement_003E5__6, current5);
							AssetElement assetElement = PreloadControllerNew.Instance.CollectAllSkillAssetsBySkillIdForDebug(_003CentityAssetElement_003E5__6, current5, new List<ECharacterLoadType> { loadType });
							if (assetElement != null)
							{
								GameModePromise gameModePromise2 = new GameModePromise();
								PreloadControllerNew.Instance.LoadAssetAsync(assetElement, (EResourceLoadPriority)105, checkLoadDependencies: false, gameModePromise2);
								list3.Add(UniTask<bool>.op_Implicit(gameModePromise2.Promise));
							}
							SSkillInfo skillInfo = _003CskillComp_003E5__3.GetSkillInfo(current5);
							if ((UnrealScriptStructProxy)(object)skillInfo != (UnrealScriptStructProxy)null)
							{
								_003CskillComp_003E5__3.GiveSkillDebug(current5);
								_003CskillTriggerComp_003E5__5?.AddSkillTriggerDebug(current5, skillInfo);
								_003CskillCdComp_003E5__4?.InitSkillCdBySkillInfo(current5, skillInfo);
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
					UniTask val10 = UniTask.WhenAll((IEnumerable<UniTask>)list3);
					val2 = val10.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSkillFightDtNewPreload_003Ed__13>(ref val2, ref this);
						return;
					}
					goto IL_069a;
					end_IL_0045:;
				}
				finally
				{
					if (num < 0)
					{
						LoadingSkillEntityIdsForDebug.Remove(_003CentityId_003E5__2);
					}
				}
				end_IL_0007:;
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

	private static ECharacterLoadType _dtSkillTypeForDebug;

	private static HashSet<int>? _loadingEntityIdsForDebug;

	private static HashSet<int>? _loadingSkillEntityIdsForDebug;

	private static HashSet<int>? _loadedEntityIdsForDebug;

	public static ECharacterLoadType DtSkillTypeForDebug => _dtSkillTypeForDebug;

	private static HashSet<int> LoadingEntityIdsForDebug => _loadingEntityIdsForDebug;

	private static HashSet<int> LoadingSkillEntityIdsForDebug => _loadingSkillEntityIdsForDebug;

	private static HashSet<int> LoadedEntityIdsForDebug => _loadedEntityIdsForDebug;

	public static void LoadSkillFightDtDebug(ECharacterLoadType loadType, int entityId = 0)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		List<Entity> list = new List<Entity>();
		if (entityId > 0)
		{
			Entity val = EntitySystem.Instance.Get(entityId);
			if (val == null)
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)36, "【debug】未找到指定entity", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
				return;
			}
			list.Add(val);
		}
		else
		{
			foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
			{
				if (allEntity.IsInit && allEntity.Entity != null)
				{
					list.Add((Entity)(object)allEntity.Entity);
				}
			}
		}
		using List<Entity>.Enumerator enumerator2 = list.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			_003C_003Ec__DisplayClass12_1 obj = new _003C_003Ec__DisplayClass12_1();
			_003C_003Ec__DisplayClass12_0 obj2;
			obj.CS_0024_003C_003E8__locals1 = obj2;
			obj.entity = enumerator2.Current;
			UniTaskExtensions.Forget(UniTask.Create((Func<UniTask>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_1._003C_003CLoadSkillFightDtDebug_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass12_1._003C_003CLoadSkillFightDtDebug_003Eb__0_003Ed obj3 = default;
				obj3._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj3._003C_003E4__this = obj;
				obj3._003C_003E1__state = -1;
				obj3._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_1._003C_003CLoadSkillFightDtDebug_003Eb__0_003Ed>(ref obj3);
				return obj3._003C_003Et__builder.Task;
			})));
		}
	}

	[AsyncStateMachine(typeof(_003CLoadSkillFightDtNewPreload_003Ed__13))]
	public static UniTask LoadSkillFightDtNewPreload(Entity entity, ECharacterLoadType loadType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSkillFightDtNewPreload_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.entity = entity;
		obj.loadType = loadType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSkillFightDtNewPreload_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void LoadFightDtDebug(int entityId = 0)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		List<Entity> list = new List<Entity>();
		if (entityId > 0)
		{
			Entity val = EntitySystem.Instance.Get(entityId);
			if (val == null)
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "【debug】未找到指定的entity", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
				return;
			}
			list.Add(val);
		}
		else
		{
			foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
			{
				if (allEntity.IsInit && allEntity.Entity != null)
				{
					list.Add((Entity)(object)allEntity.Entity);
				}
			}
		}
		using List<Entity>.Enumerator enumerator2 = list.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			_003C_003Ec__DisplayClass14_0 obj = new _003C_003Ec__DisplayClass14_0();
			obj.entity = enumerator2.Current;
			UniTaskExtensions.Forget(UniTask.Create((Func<UniTask>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_0._003C_003CLoadFightDtDebug_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass14_0._003C_003CLoadFightDtDebug_003Eb__0_003Ed obj2 = default;
				obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj2._003C_003E4__this = obj;
				obj2._003C_003E1__state = -1;
				obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_0._003C_003CLoadFightDtDebug_003Eb__0_003Ed>(ref obj2);
				return obj2._003C_003Et__builder.Task;
			})));
		}
	}

	[AsyncStateMachine(typeof(_003CLoadCharacterFightDtNewPreload_003Ed__15))]
	public static UniTask LoadCharacterFightDtNewPreload(Entity entity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCharacterFightDtNewPreload_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.entity = entity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCharacterFightDtNewPreload_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadFightDtNewPreload_003Ed__16))]
	public static UniTask LoadFightDtNewPreload(Entity entity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadFightDtNewPreload_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.entity = entity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadFightDtNewPreload_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void SetFightDtTypeForDebug(ECharacterLoadType dtType = ECharacterLoadType.通用)
	{
		if (dtType != DtSkillTypeForDebug)
		{
			_dtSkillTypeForDebug = dtType;
			ChatRequest val = ChatRequest.Create();
			val.ChannelId = 0;
			val.Content = $"@ChangeInstFightInfoDtType {dtType}";
			Net.Instance.Call((ERequestMessageId)25459, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
			{
			}), 0);
			EventSystem.Instance.Emit(EEventName.SetFightDtTypeForDebug);
		}
	}

	static FightDebugUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_dtSkillTypeForDebug = ECharacterLoadType.通用;
		_loadingEntityIdsForDebug = new HashSet<int>();
		_loadingSkillEntityIdsForDebug = new HashSet<int>();
		_loadedEntityIdsForDebug = new HashSet<int>();
	}

	public static void ResetStaticDefaultValue()
	{
		_dtSkillTypeForDebug = ECharacterLoadType.通用;
		_loadingEntityIdsForDebug = null;
		_loadingSkillEntityIdsForDebug = null;
		_loadedEntityIdsForDebug = null;
	}
}
