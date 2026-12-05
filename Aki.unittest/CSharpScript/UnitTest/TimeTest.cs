using System;
using Cysharp.Threading.Tasks;

namespace CSharpScript.UnitTest;

[UnitTest]
public class TimeTest : UnitTestBase
{
	public override string Name => "TimeTest";

	public override UniTask<bool> Run(params object[] args)
	{
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		long num = (long)(DateTime.Now - new DateTime(1970, 1, 1)).TotalMilliseconds;
		long num2 = num / 1000;
		Time.Instance.SetServerTimeStamp((double)num);
		Info("TimeUtil.DateFormat()  格式(yyyy.MM.dd-HH.mm.ss.fff) " + TimeUtil.Instance.DateFormat(DateTime.Now), default(ReadOnlySpan<(string, object)>));
		Info("TimeUtil.DateFormat2() 格式(yyyy-MM-dd HH:mm:ss) " + TimeUtil.Instance.DateFormat2(DateTime.Now), default(ReadOnlySpan<(string, object)>));
		Info("TimeUtil.DateFormat3() 格式(yyyy/MM/dd HH:mm) " + TimeUtil.Instance.DateFormat3(DateTime.Now), default(ReadOnlySpan<(string, object)>));
		Info("TimeUtil.DateFormat4() 格式(yyyy/MM/dd) " + TimeUtil.Instance.DateFormat4(DateTime.Now), default(ReadOnlySpan<(string, object)>));
		Info("TimeUtil.DateFormat5() 格式(yyyy-MM-dd HH:mm:ss) " + TimeUtil.Instance.DateFormat5(DateTime.Now), default(ReadOnlySpan<(string, object)>));
		Info("TimeUtil.DateFormat4String() 格式(yyyy/MM/dd) " + TimeUtil.Instance.DateFormat4String((double)num2), default(ReadOnlySpan<(string, object)>));
		Info("TimeUtil.DateFormat6String() 格式(MM.dd) " + TimeUtil.Instance.DateFormat6String((double)num), default(ReadOnlySpan<(string, object)>));
		Info("TimeUtil.DateFormat7String() 格式(HH:mm) " + TimeUtil.Instance.DateFormat7String((double)num), default(ReadOnlySpan<(string, object)>));
		Info($"TimeUtil.GetServerUnixTime() {TimeUtil.Instance.GetServerUnixTime()}", default(ReadOnlySpan<(string, object)>));
		Info("TimeUtil.DateFormatString() 格式(yyyy/MM/dd HH:mm:ss) " + TimeUtil.Instance.DateFormatString((double)num2), default(ReadOnlySpan<(string, object)>));
		Info("TimeUtil.DateFormatString2() 格式(yyyyMMddHHmmss) " + TimeUtil.Instance.DateFormatString2((double)num2), default(ReadOnlySpan<(string, object)>));
		Info("TimeUtil.GetTimeString() 格式(07:24) " + TimeUtil.Instance.GetTimeString(500.0), default(ReadOnlySpan<(string, object)>));
		return UniTask.FromResult<bool>(true);
	}
}
