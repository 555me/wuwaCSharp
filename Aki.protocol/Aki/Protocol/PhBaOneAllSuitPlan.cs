using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhBaOneAllSuitPlan : IMessage<PhBaOneAllSuitPlan>, IMessage, IEquatable<PhBaOneAllSuitPlan>, IDeepCloneable<PhBaOneAllSuitPlan>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SuitPlanListFieldNumber = 1;

	private static readonly FieldCodec<PhBaOneSuitPlan> _repeated_suitPlanList_codec = FieldCodec.ForMessage<PhBaOneSuitPlan>(10u, PhBaOneSuitPlan.Parser);

	private readonly RepeatedField<PhBaOneSuitPlan> suitPlanList_ = new RepeatedField<PhBaOneSuitPlan>();

	public const int NameFieldNumber = 2;

	private string name_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhBaOneSuitPlan> SuitPlanList => suitPlanList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static PhBaOneAllSuitPlan Create()
	{
		return new PhBaOneAllSuitPlan();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaOneAllSuitPlan()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaOneAllSuitPlan(PhBaOneAllSuitPlan other)
		: this()
	{
		suitPlanList_ = other.suitPlanList_.Clone();
		name_ = other.name_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaOneAllSuitPlan Clone()
	{
		return new PhBaOneAllSuitPlan(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhBaOneAllSuitPlan);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhBaOneAllSuitPlan other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!suitPlanList_.Equals(other.suitPlanList_))
		{
			return false;
		}
		if (Name != other.Name)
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
		num ^= ((object)suitPlanList_).GetHashCode();
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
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
		suitPlanList_.WriteTo(ref output, _repeated_suitPlanList_codec);
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(Name);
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
		num += suitPlanList_.CalculateSize(_repeated_suitPlanList_codec);
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhBaOneAllSuitPlan other)
	{
		if (other != null)
		{
			suitPlanList_.Add((IEnumerable<PhBaOneSuitPlan>)other.suitPlanList_);
			if (other.Name.Length != 0)
			{
				Name = other.Name;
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
			case 10u:
				suitPlanList_.AddEntriesFrom(ref input, _repeated_suitPlanList_codec);
				break;
			case 18u:
				Name = input.ReadString();
				break;
			}
		}
	}
}
