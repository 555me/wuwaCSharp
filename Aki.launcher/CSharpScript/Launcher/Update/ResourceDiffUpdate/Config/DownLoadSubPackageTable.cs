using System.Collections.Generic;
using CSharpScript.Launcher.Define.SimpleTabel;
using Google.FlatBuffers;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class DownLoadSubPackageTable : TableReader<DownLoadSubPackageRow>
{
	protected override string GetTableName()
	{
		return "DownLoadSubPackage";
	}

	protected override string GetDbFile()
	{
		return "db_download.db";
	}

	protected override string GetIdString()
	{
		return "Id";
	}

	public override DownLoadSubPackageRow Parse(ByteBuffer byteBuffer)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		DownLoadSubPackageRow downLoadSubPackageRow = new DownLoadSubPackageRow();
		int num = byteBuffer.GetInt(byteBuffer.Position) + byteBuffer.Position;
		Table val = new Table(num, byteBuffer);
		int num2 = 0;
		num2 = val.__offset(4);
		downLoadSubPackageRow.Id = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(6);
		downLoadSubPackageRow.Version = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(8);
		downLoadSubPackageRow.SortId = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(10);
		downLoadSubPackageRow.Type = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(12);
		downLoadSubPackageRow.BelongBranch = ((num2 == 0) ? 1 : byteBuffer.GetInt(num + num2));
		downLoadSubPackageRow.Area = new List<int>(TableReaderUtil.ReadArray(14, byteBuffer, num, (ByteBuffer bb, int pos) => bb.GetInt(pos)));
		num2 = val.__offset(16);
		downLoadSubPackageRow.BelongKey = num2 != 0 && byteBuffer.Get(num + num2) != 0;
		num2 = val.__offset(18);
		downLoadSubPackageRow.Title = ((num2 != 0) ? (val.__string(num + num2) ?? "") : "");
		return downLoadSubPackageRow;
	}
}
