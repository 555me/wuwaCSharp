using System.Collections.Generic;
using CSharpScript.Launcher.Define.SimpleTabel;
using Google.FlatBuffers;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class RecallConfigTable : TableReader<RecallConfigRow>
{
	protected override string GetTableName()
	{
		return "RecallConfig";
	}

	protected override string GetDbFile()
	{
		return "db_questrecall.db";
	}

	protected override string GetIdString()
	{
		return "RecallId";
	}

	public override RecallConfigRow Parse(ByteBuffer byteBuffer)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		RecallConfigRow recallConfigRow = new RecallConfigRow();
		int num = byteBuffer.GetInt(byteBuffer.Position) + byteBuffer.Position;
		int num2 = 0;
		Table val = new Table(num, byteBuffer);
		num2 = val.__offset(4);
		recallConfigRow.RecallId = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		recallConfigRow.QuestIds = new List<int>(TableReaderUtil.ReadArray(8, byteBuffer, num, (ByteBuffer bb, int pos) => bb.GetInt(pos)));
		return recallConfigRow;
	}
}
