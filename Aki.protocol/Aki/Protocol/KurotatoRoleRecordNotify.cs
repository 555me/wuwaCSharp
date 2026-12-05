using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoRoleRecordNotify)]
public sealed class KurotatoRoleRecordNotify : IMessage<KurotatoRoleRecordNotify>, IMessage, IEquatable<KurotatoRoleRecordNotify>, IDeepCloneable<KurotatoRoleRecordNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int KurotatoRoleSaveStateFieldNumber = 4;

	private KurotatoRoleSaveState kurotatoRoleSaveState_;

	public const int IsPopViewFieldNumber = 2;

	private bool isPopView_;

	public const int InstInfosFieldNumber = 1;

	private static readonly FieldCodec<KurotatoInstInfo> _repeated_instInfos_codec = FieldCodec.ForMessage<KurotatoInstInfo>(10u, KurotatoInstInfo.Parser);

	private readonly RepeatedField<KurotatoInstInfo> instInfos_ = new RepeatedField<KurotatoInstInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoRoleSaveState KurotatoRoleSaveState
	{
		get
		{
			return kurotatoRoleSaveState_;
		}
		set
		{
			kurotatoRoleSaveState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPopView
	{
		get
		{
			return isPopView_;
		}
		set
		{
			isPopView_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KurotatoInstInfo> InstInfos => instInfos_;

	public static KurotatoRoleRecordNotify Create()
	{
		return new KurotatoRoleRecordNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoRoleRecordNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoRoleRecordNotify(KurotatoRoleRecordNotify other)
		: this()
	{
		kurotatoRoleSaveState_ = other.kurotatoRoleSaveState_;
		isPopView_ = other.isPopView_;
		instInfos_ = other.instInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoRoleRecordNotify Clone()
	{
		return new KurotatoRoleRecordNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoRoleRecordNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoRoleRecordNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (KurotatoRoleSaveState != other.KurotatoRoleSaveState)
		{
			return false;
		}
		if (IsPopView != other.IsPopView)
		{
			return false;
		}
		if (!instInfos_.Equals(other.instInfos_))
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
		if (KurotatoRoleSaveState != KurotatoRoleSaveState.Undefine)
		{
			num ^= KurotatoRoleSaveState.GetHashCode();
		}
		if (IsPopView)
		{
			num ^= IsPopView.GetHashCode();
		}
		num ^= ((object)instInfos_).GetHashCode();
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
		instInfos_.WriteTo(ref output, _repeated_instInfos_codec);
		if (IsPopView)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsPopView);
		}
		if (KurotatoRoleSaveState != KurotatoRoleSaveState.Undefine)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)KurotatoRoleSaveState);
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
		if (KurotatoRoleSaveState != KurotatoRoleSaveState.Undefine)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KurotatoRoleSaveState);
		}
		if (IsPopView)
		{
			num += 2;
		}
		num += instInfos_.CalculateSize(_repeated_instInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoRoleRecordNotify other)
	{
		if (other != null)
		{
			if (other.KurotatoRoleSaveState != KurotatoRoleSaveState.Undefine)
			{
				KurotatoRoleSaveState = other.KurotatoRoleSaveState;
			}
			if (other.IsPopView)
			{
				IsPopView = other.IsPopView;
			}
			instInfos_.Add((IEnumerable<KurotatoInstInfo>)other.instInfos_);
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
				instInfos_.AddEntriesFrom(ref input, _repeated_instInfos_codec);
				break;
			case 16u:
				IsPopView = input.ReadBool();
				break;
			case 32u:
				KurotatoRoleSaveState = (KurotatoRoleSaveState)input.ReadEnum();
				break;
			}
		}
	}
}
