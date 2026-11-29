using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CiacconaChapterResultPbData : IMessage<CiacconaChapterResultPbData>, IMessage, IEquatable<CiacconaChapterResultPbData>, IDeepCloneable<CiacconaChapterResultPbData>, IBufferMessage
{
	private static readonly MessageParser<CiacconaChapterResultPbData> _parser = new MessageParser<CiacconaChapterResultPbData>((Func<CiacconaChapterResultPbData>)(() => new CiacconaChapterResultPbData()));

	private UnknownFieldSet _unknownFields;

	public const int ResultIdFieldNumber = 1;

	private int resultId_;

	public const int FinishFieldNumber = 2;

	private bool finish_;

	public const int TakeRewardFieldNumber = 3;

	private bool takeReward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CiacconaChapterResultPbData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ResultId
	{
		get
		{
			return resultId_;
		}
		set
		{
			resultId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Finish
	{
		get
		{
			return finish_;
		}
		set
		{
			finish_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool TakeReward
	{
		get
		{
			return takeReward_;
		}
		set
		{
			takeReward_ = value;
		}
	}

	public static CiacconaChapterResultPbData Create()
	{
		return new CiacconaChapterResultPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaChapterResultPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaChapterResultPbData(CiacconaChapterResultPbData other)
		: this()
	{
		resultId_ = other.resultId_;
		finish_ = other.finish_;
		takeReward_ = other.takeReward_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaChapterResultPbData Clone()
	{
		return new CiacconaChapterResultPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CiacconaChapterResultPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CiacconaChapterResultPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ResultId != other.ResultId)
		{
			return false;
		}
		if (Finish != other.Finish)
		{
			return false;
		}
		if (TakeReward != other.TakeReward)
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
		if (ResultId != 0)
		{
			num ^= ResultId.GetHashCode();
		}
		if (Finish)
		{
			num ^= Finish.GetHashCode();
		}
		if (TakeReward)
		{
			num ^= TakeReward.GetHashCode();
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
		if (ResultId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ResultId);
		}
		if (Finish)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Finish);
		}
		if (TakeReward)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(TakeReward);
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
		if (ResultId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ResultId);
		}
		if (Finish)
		{
			num += 2;
		}
		if (TakeReward)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CiacconaChapterResultPbData other)
	{
		if (other != null)
		{
			if (other.ResultId != 0)
			{
				ResultId = other.ResultId;
			}
			if (other.Finish)
			{
				Finish = other.Finish;
			}
			if (other.TakeReward)
			{
				TakeReward = other.TakeReward;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 8u:
				ResultId = input.ReadInt32();
				break;
			case 16u:
				Finish = input.ReadBool();
				break;
			case 24u:
				TakeReward = input.ReadBool();
				break;
			}
		}
	}
}
