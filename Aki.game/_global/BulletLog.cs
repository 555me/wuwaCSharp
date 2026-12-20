using System;
using Aki.Protocol;

public class BulletLog
{
	public static void Debug(bool gasDebug, ELogAuthor author, Entity? owner, string message, BulletInfo? bulletInfo, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		LogImpl(gasDebug, (ELogLevel)3, author, owner, message, bulletInfo, pairs);
	}

	public static void Info(bool gasDebug, ELogAuthor author, Entity? owner, string message, BulletInfo? bulletInfo, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		LogImpl(gasDebug, (ELogLevel)2, author, owner, message, bulletInfo, pairs);
	}

	public static void Warn(bool gasDebug, ELogAuthor author, Entity? owner, string message, BulletInfo? bulletInfo, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		LogImpl(gasDebug, (ELogLevel)1, author, owner, message, bulletInfo, pairs);
	}

	public static void Error(bool gasDebug, ELogAuthor author, Entity? owner, string message, BulletInfo? bulletInfo, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		LogImpl(gasDebug, (ELogLevel)0, author, owner, message, bulletInfo, pairs);
	}

	private static void LogImpl(bool gasDebug, ELogLevel logLevel, ELogAuthor author, Entity? owner, string message, BulletInfo? bulletInfo, params ReadOnlySpan<(string, object?)> pairs)
	{
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		if (bulletInfo != null)
		{
			int bulletEntityId = bulletInfo.BulletEntityId;
			ActiveBulletHandle bulletHandleById = BulletModel.Instance.GetBulletHandleById(bulletEntityId);
			ReadOnlySpan<(string, object)> readOnlySpan = pairs;
			int num = 0;
			(string, object)[] array = new (string, object)[5 + readOnlySpan.Length];
			readOnlySpan.CopyTo(new Span<(string, object)>(array).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			array[num] = ("子弹表ID", bulletInfo.BulletRowName);
			num++;
			array[num] = ("子弹实体ID", bulletEntityId);
			num++;
			array[num] = ("发射者实体ID", bulletInfo.AttackerCreatureDataComp?.GetCreatureDataId());
			num++;
			array[num] = ("发射者名称", bulletInfo.AttackerActorComp?.Owner);
			num++;
			array[num] = ("子弹服务器ID", $"{((bulletHandleById != null) ? new int?(bulletHandleById.PlayerId) : ((int?)null))},{((bulletHandleById != null) ? new int?(bulletHandleById.HandleId) : ((int?)null))}");
			ReadOnlySpan<(string, object)> readOnlySpan2 = new ReadOnlySpan<(string, object)>(array);
			if (gasDebug)
			{
			}
			Log.Instance.LogWithLevel(logLevel, (ELogModule)74, author, message, readOnlySpan2);
		}
		else
		{
			if (gasDebug)
			{
			}
			Log.Instance.LogWithLevel(logLevel, (ELogModule)74, author, message, pairs);
		}
	}
}
