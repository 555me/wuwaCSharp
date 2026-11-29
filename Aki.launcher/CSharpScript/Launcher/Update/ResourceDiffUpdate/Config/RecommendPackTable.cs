using System.Collections.Generic;
using CSharpScript.Launcher.Define.SimpleTabel;
using Google.FlatBuffers;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class RecommendPackTable : TableReader<RecommendPackRow>
{
	protected override string GetTableName()
	{
		return "RecommendPack";
	}

	protected override string GetDbFile()
	{
		return "db_download.db";
	}

	protected override string GetIdString()
	{
		return "Id";
	}

	public override RecommendPackRow Parse(ByteBuffer byteBuffer)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		RecommendPackRow recommendPackRow = new RecommendPackRow();
		int num = byteBuffer.GetInt(byteBuffer.Position) + byteBuffer.Position;
		Table val = new Table(num, byteBuffer);
		int num2 = 0;
		num2 = val.__offset(4);
		recommendPackRow.Id = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		recommendPackRow.FinishQuest = new List<int>(TableReaderUtil.ReadArray(6, byteBuffer, num, (ByteBuffer bb, int pos) => bb.GetInt(pos)));
		recommendPackRow.UnfinishQuest = new List<int>(TableReaderUtil.ReadArray(8, byteBuffer, num, (ByteBuffer bb, int pos) => bb.GetInt(pos)));
		recommendPackRow.Source = new List<int>(TableReaderUtil.ReadArray(10, byteBuffer, num, (ByteBuffer bb, int pos) => bb.GetInt(pos)));
		recommendPackRow.VideoQuestId = new List<int>(TableReaderUtil.ReadArray(12, byteBuffer, num, (ByteBuffer bb, int pos) => bb.GetInt(pos)));
		return recommendPackRow;
	}
}
