using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnrealEngine;

public static class NpcCombineLoader
{
	public static bool Load(AActor actor, USkeletalMeshComponent mainMesh, UKuroNpcCombineAsset asset, in FTransform partTransform, IEnumerable<string>? initialHiddenAttachTypes = null)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		long timestamp = Stopwatch.GetTimestamp();
		string item = (((UnrealObject)actor).IsValid() ? ((UnrealUObject)actor).GetPathName() : "<invalid>");
		string item2 = (((UnrealObject)asset).IsValid() ? ((UnrealUObject)asset).GetPathName() : "<invalid>");
		string item3 = (((UnrealObject)mainMesh).IsValid() ? ((UnrealUObject)mainMesh).GetPathName() : "<invalid>");
		string item4 = "<未转换>";
		try
		{
			TArray<FName> val = new TArray<FName>();
			try
			{
				TArray<USkeletalMeshComponent> val2 = new TArray<USkeletalMeshComponent>();
				try
				{
					if (initialHiddenAttachTypes != null)
					{
						foreach (string initialHiddenAttachType in initialHiddenAttachTypes)
						{
							val.Add(new FName(initialHiddenAttachType));
						}
					}
					item4 = string.Join(", ", (IEnumerable<FName>)val);
					if (Log.Instance.CheckInfo())
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("Actor", item);
						buffer[1] = ("DA", item2);
						buffer[2] = ("MainMesh", item3);
						buffer[3] = ("InitialHiddenAttachTypes", item4);
						instance.Info((ELogModule)29, (ELogAuthor)125, "[NpcCombine] 开始原生组装", (ReadOnlySpan<(string, object)>)buffer);
					}
					Log.Instance.CheckDebug();
					string empty = string.Empty;
					if (UKuroNpcLoader.LoadNpcWithOptions(actor, mainMesh, asset, ref partTransform, ref val, ref val2, ref empty))
					{
						if (Log.Instance.CheckInfo())
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
							buffer2[0] = ("Actor", item);
							buffer2[1] = ("DA", item2);
							buffer2[2] = ("ComponentCount", val2?.Count ?? 0);
							buffer2[3] = ("ElapsedMs", Stopwatch.GetElapsedTime(timestamp).TotalMilliseconds);
							instance2.Info((ELogModule)29, (ELogAuthor)125, "[NpcCombine] 原生组装成功", (ReadOnlySpan<(string, object)>)buffer2);
						}
						if (Log.Instance.CheckDebug() && val2 != null)
						{
							Enumerator<USkeletalMeshComponent> enumerator2 = val2.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									USkeletalMeshComponent current2 = enumerator2.Current;
									if (current2 == null)
									{
										_ = 1;
									}
									else
										_ = !((UnrealObject)current2).IsValid();
								}
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						return true;
					}
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray6<(string, object)> buffer3 = default;
					buffer3[0] = ("Actor", item);
					buffer3[1] = ("DA", item2);
					buffer3[2] = ("MainMesh", item3);
					buffer3[3] = ("InitialHiddenAttachTypes", item4);
					buffer3[4] = ("Error", empty);
					buffer3[5] = ("ElapsedMs", Stopwatch.GetElapsedTime(timestamp).TotalMilliseconds);
					instance3.Error((ELogModule)29, (ELogAuthor)125, "[NpcCombine] 原生组装失败", (ReadOnlySpan<(string, object)>)buffer3);
					return false;
				}
				finally
				{
					if (val2 != null)
					{
						((UnrealProxyObject)val2).Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer4 = default;
			buffer4[0] = ("Actor", item);
			buffer4[1] = ("DA", item2);
			buffer4[2] = ("MainMesh", item3);
			buffer4[3] = ("InitialHiddenAttachTypes", item4);
			buffer4[4] = ("Exception", ex.ToString());
			buffer4[5] = ("ElapsedMs", Stopwatch.GetElapsedTime(timestamp).TotalMilliseconds);
			instance4.Error((ELogModule)29, (ELogAuthor)125, "[NpcCombine] 调用异常，请检查原生模块与生成绑定是否匹配", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
	}

	public static void Clear(AActor? actor)
	{
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			string item = (Log.Instance.CheckInfo() ? ((UnrealUObject)actor).GetPathName() : string.Empty);
			Log.Instance.Info((ELogModule)29, (ELogAuthor)125, "[NpcCombine] 开始清理原生组装", new ReadOnlySpan<(string, object)>(("Actor", (object)item)));
			UKuroNpcLoader.ClearNpc(actor);
			Log.Instance.Info((ELogModule)29, (ELogAuthor)125, "[NpcCombine] 原生组装清理完成", new ReadOnlySpan<(string, object)>(("Actor", (object)item)));
		}
	}
}
