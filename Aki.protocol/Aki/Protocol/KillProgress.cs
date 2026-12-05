using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KillProgress : IMessage<KillProgress>, IMessage, IEquatable<KillProgress>, IDeepCloneable<KillProgress>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MonIdFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_monId_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> monId_ = new RepeatedField<int>();

	public const int PrefabNumFieldNumber = 2;

	private int prefabNum_;

	public const int CurrNumFieldNumber = 3;

	private int currNum_;

	public const int TotalNumFieldNumber = 4;

	private int totalNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MonId => monId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PrefabNum
	{
		get
		{
			return prefabNum_;
		}
		set
		{
			prefabNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrNum
	{
		get
		{
			return currNum_;
		}
		set
		{
			currNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalNum
	{
		get
		{
			return totalNum_;
		}
		set
		{
			totalNum_ = value;
		}
	}

	public static KillProgress Create()
	{
		return new KillProgress();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillProgress()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillProgress(KillProgress other)
		: this()
	{
		monId_ = other.monId_.Clone();
		prefabNum_ = other.prefabNum_;
		currNum_ = other.currNum_;
		totalNum_ = other.totalNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillProgress Clone()
	{
		return new KillProgress(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KillProgress);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KillProgress other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!monId_.Equals(other.monId_))
		{
			return false;
		}
		if (PrefabNum != other.PrefabNum)
		{
			return false;
		}
		if (CurrNum != other.CurrNum)
		{
			return false;
		}
		if (TotalNum != other.TotalNum)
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
		num ^= ((object)monId_).GetHashCode();
		if (PrefabNum != 0)
		{
			num ^= PrefabNum.GetHashCode();
		}
		if (CurrNum != 0)
		{
			num ^= CurrNum.GetHashCode();
		}
		if (TotalNum != 0)
		{
			num ^= TotalNum.GetHashCode();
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
		monId_.WriteTo(ref output, _repeated_monId_codec);
		if (PrefabNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PrefabNum);
		}
		if (CurrNum != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurrNum);
		}
		if (TotalNum != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TotalNum);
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
		num += monId_.CalculateSize(_repeated_monId_codec);
		if (PrefabNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrefabNum);
		}
		if (CurrNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrNum);
		}
		if (TotalNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KillProgress other)
	{
		if (other != null)
		{
			monId_.Add((IEnumerable<int>)other.monId_);
			if (other.PrefabNum != 0)
			{
				PrefabNum = other.PrefabNum;
			}
			if (other.CurrNum != 0)
			{
				CurrNum = other.CurrNum;
			}
			if (other.TotalNum != 0)
			{
				TotalNum = other.TotalNum;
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
			case 10u:
				monId_.AddEntriesFrom(ref input, _repeated_monId_codec);
				break;
			case 16u:
				PrefabNum = input.ReadInt32();
				break;
			case 24u:
				CurrNum = input.ReadInt32();
				break;
			case 32u:
				TotalNum = input.ReadInt32();
				break;
			}
		}
	}
}
