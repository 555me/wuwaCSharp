using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorTaskTreePb : IMessage<MotorTaskTreePb>, IMessage, IEquatable<MotorTaskTreePb>, IDeepCloneable<MotorTaskTreePb>, IBufferMessage
{
	private static readonly MessageParser<MotorTaskTreePb> _parser = new MessageParser<MotorTaskTreePb>((Func<MotorTaskTreePb>)(() => new MotorTaskTreePb()));

	private UnknownFieldSet _unknownFields;

	public const int TreeIdFieldNumber = 1;

	private int treeId_;

	public const int TasksFieldNumber = 2;

	private static readonly FieldCodec<MotorTaskPb> _repeated_tasks_codec = FieldCodec.ForMessage<MotorTaskPb>(18u, MotorTaskPb.Parser);

	private readonly RepeatedField<MotorTaskPb> tasks_ = new RepeatedField<MotorTaskPb>();

	public const int TpRewardedFieldNumber = 3;

	private int tpRewarded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorTaskTreePb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TreeId
	{
		get
		{
			return treeId_;
		}
		set
		{
			treeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorTaskPb> Tasks => tasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TpRewarded
	{
		get
		{
			return tpRewarded_;
		}
		set
		{
			tpRewarded_ = value;
		}
	}

	public static MotorTaskTreePb Create()
	{
		return new MotorTaskTreePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorTaskTreePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorTaskTreePb(MotorTaskTreePb other)
		: this()
	{
		treeId_ = other.treeId_;
		tasks_ = other.tasks_.Clone();
		tpRewarded_ = other.tpRewarded_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorTaskTreePb Clone()
	{
		return new MotorTaskTreePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorTaskTreePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorTaskTreePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreeId != other.TreeId)
		{
			return false;
		}
		if (!tasks_.Equals(other.tasks_))
		{
			return false;
		}
		if (TpRewarded != other.TpRewarded)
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
		if (TreeId != 0)
		{
			num ^= TreeId.GetHashCode();
		}
		num ^= ((object)tasks_).GetHashCode();
		if (TpRewarded != 0)
		{
			num ^= TpRewarded.GetHashCode();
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
		if (TreeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TreeId);
		}
		tasks_.WriteTo(ref output, _repeated_tasks_codec);
		if (TpRewarded != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TpRewarded);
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
		if (TreeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreeId);
		}
		num += tasks_.CalculateSize(_repeated_tasks_codec);
		if (TpRewarded != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TpRewarded);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorTaskTreePb other)
	{
		if (other != null)
		{
			if (other.TreeId != 0)
			{
				TreeId = other.TreeId;
			}
			tasks_.Add((IEnumerable<MotorTaskPb>)other.tasks_);
			if (other.TpRewarded != 0)
			{
				TpRewarded = other.TpRewarded;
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
				TreeId = input.ReadInt32();
				break;
			case 18u:
				tasks_.AddEntriesFrom(ref input, _repeated_tasks_codec);
				break;
			case 24u:
				TpRewarded = input.ReadInt32();
				break;
			}
		}
	}
}
