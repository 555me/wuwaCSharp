using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleOrWeaponUpView : IMessage<RoleOrWeaponUpView>, IMessage, IEquatable<RoleOrWeaponUpView>, IDeepCloneable<RoleOrWeaponUpView>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SurvivorsOptionFieldNumber = 1;

	private SurvivorsOption survivorsOption_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOption SurvivorsOption
	{
		get
		{
			return survivorsOption_;
		}
		set
		{
			survivorsOption_ = value;
		}
	}

	public static RoleOrWeaponUpView Create()
	{
		return new RoleOrWeaponUpView();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleOrWeaponUpView()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleOrWeaponUpView(RoleOrWeaponUpView other)
		: this()
	{
		survivorsOption_ = ((other.survivorsOption_ != null) ? other.survivorsOption_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleOrWeaponUpView Clone()
	{
		return new RoleOrWeaponUpView(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleOrWeaponUpView);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleOrWeaponUpView other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(SurvivorsOption, other.SurvivorsOption))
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
		if (survivorsOption_ != null)
		{
			num ^= SurvivorsOption.GetHashCode();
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
		if (survivorsOption_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)SurvivorsOption);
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
		if (survivorsOption_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsOption);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleOrWeaponUpView other)
	{
		if (other == null)
		{
			return;
		}
		if (other.survivorsOption_ != null)
		{
			if (survivorsOption_ == null)
			{
				SurvivorsOption = new SurvivorsOption();
			}
			SurvivorsOption.MergeFrom(other.SurvivorsOption);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (survivorsOption_ == null)
			{
				SurvivorsOption = new SurvivorsOption();
			}
			input.ReadMessage((IMessage)(object)SurvivorsOption);
		}
	}
}
