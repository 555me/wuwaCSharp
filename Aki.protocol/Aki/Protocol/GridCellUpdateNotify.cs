using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GridCellUpdateNotify)]
public sealed class GridCellUpdateNotify : IMessage<GridCellUpdateNotify>, IMessage, IEquatable<GridCellUpdateNotify>, IDeepCloneable<GridCellUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsAddFieldNumber = 15;

	private bool isAdd_;

	public const int LevelGridDataFieldNumber = 2;

	private LevelGridPbData levelGridData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsAdd
	{
		get
		{
			return isAdd_;
		}
		set
		{
			isAdd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelGridPbData LevelGridData
	{
		get
		{
			return levelGridData_;
		}
		set
		{
			levelGridData_ = value;
		}
	}

	public static GridCellUpdateNotify Create()
	{
		return new GridCellUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridCellUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridCellUpdateNotify(GridCellUpdateNotify other)
		: this()
	{
		isAdd_ = other.isAdd_;
		levelGridData_ = ((other.levelGridData_ != null) ? other.levelGridData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridCellUpdateNotify Clone()
	{
		return new GridCellUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GridCellUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GridCellUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsAdd != other.IsAdd)
		{
			return false;
		}
		if (!object.Equals(LevelGridData, other.LevelGridData))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsAdd)
		{
			num ^= IsAdd.GetHashCode();
		}
		if (levelGridData_ != null)
		{
			num ^= LevelGridData.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (levelGridData_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)LevelGridData);
		}
		if (IsAdd)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(IsAdd);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IsAdd)
		{
			num += 2;
		}
		if (levelGridData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LevelGridData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GridCellUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IsAdd)
		{
			IsAdd = other.IsAdd;
		}
		if (other.levelGridData_ != null)
		{
			if (levelGridData_ == null)
			{
				LevelGridData = new LevelGridPbData();
			}
			LevelGridData.MergeFrom(other.LevelGridData);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 18u:
				if (levelGridData_ == null)
				{
					LevelGridData = new LevelGridPbData();
				}
				input.ReadMessage((IMessage)(object)LevelGridData);
				break;
			case 120u:
				IsAdd = input.ReadBool();
				break;
			}
		}
	}
}
