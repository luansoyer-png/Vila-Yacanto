; ModuleID = 'compressed_assemblies.arm64-v8a.ll'
source_filename = "compressed_assemblies.arm64-v8a.ll"
target datalayout = "e-m:e-i8:8:32-i16:16:32-i64:64-i128:128-n32:64-S128"
target triple = "aarch64-unknown-linux-android21"

%struct.CompressedAssemblies = type {
	i32, ; uint32_t count
	ptr ; CompressedAssemblyDescriptor descriptors
}

%struct.CompressedAssemblyDescriptor = type {
	i32, ; uint32_t uncompressed_file_size
	i8, ; bool loaded
	ptr ; uint8_t data
}

@compressed_assemblies = dso_local local_unnamed_addr global %struct.CompressedAssemblies {
	i32 53, ; uint32_t count (0x35)
	ptr @compressed_assembly_descriptors; CompressedAssemblyDescriptor* descriptors
}, align 8

@compressed_assembly_descriptors = internal dso_local global [53 x %struct.CompressedAssemblyDescriptor] [
	%struct.CompressedAssemblyDescriptor {
		i32 147968, ; uint32_t uncompressed_file_size (0x24200)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_0; uint8_t* data (0x0)
	}, ; 0
	%struct.CompressedAssemblyDescriptor {
		i32 19016, ; uint32_t uncompressed_file_size (0x4a48)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_1; uint8_t* data (0x0)
	}, ; 1
	%struct.CompressedAssemblyDescriptor {
		i32 599552, ; uint32_t uncompressed_file_size (0x92600)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_2; uint8_t* data (0x0)
	}, ; 2
	%struct.CompressedAssemblyDescriptor {
		i32 11264, ; uint32_t uncompressed_file_size (0x2c00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_3; uint8_t* data (0x0)
	}, ; 3
	%struct.CompressedAssemblyDescriptor {
		i32 7680, ; uint32_t uncompressed_file_size (0x1e00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_4; uint8_t* data (0x0)
	}, ; 4
	%struct.CompressedAssemblyDescriptor {
		i32 9216, ; uint32_t uncompressed_file_size (0x2400)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_5; uint8_t* data (0x0)
	}, ; 5
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size (0x1400)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_6; uint8_t* data (0x0)
	}, ; 6
	%struct.CompressedAssemblyDescriptor {
		i32 10752, ; uint32_t uncompressed_file_size (0x2a00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_7; uint8_t* data (0x0)
	}, ; 7
	%struct.CompressedAssemblyDescriptor {
		i32 15360, ; uint32_t uncompressed_file_size (0x3c00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_8; uint8_t* data (0x0)
	}, ; 8
	%struct.CompressedAssemblyDescriptor {
		i32 48128, ; uint32_t uncompressed_file_size (0xbc00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_9; uint8_t* data (0x0)
	}, ; 9
	%struct.CompressedAssemblyDescriptor {
		i32 27136, ; uint32_t uncompressed_file_size (0x6a00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_10; uint8_t* data (0x0)
	}, ; 10
	%struct.CompressedAssemblyDescriptor {
		i32 4608, ; uint32_t uncompressed_file_size (0x1200)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_11; uint8_t* data (0x0)
	}, ; 11
	%struct.CompressedAssemblyDescriptor {
		i32 60416, ; uint32_t uncompressed_file_size (0xec00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_12; uint8_t* data (0x0)
	}, ; 12
	%struct.CompressedAssemblyDescriptor {
		i32 19968, ; uint32_t uncompressed_file_size (0x4e00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_13; uint8_t* data (0x0)
	}, ; 13
	%struct.CompressedAssemblyDescriptor {
		i32 30720, ; uint32_t uncompressed_file_size (0x7800)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_14; uint8_t* data (0x0)
	}, ; 14
	%struct.CompressedAssemblyDescriptor {
		i32 20480, ; uint32_t uncompressed_file_size (0x5000)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_15; uint8_t* data (0x0)
	}, ; 15
	%struct.CompressedAssemblyDescriptor {
		i32 16384, ; uint32_t uncompressed_file_size (0x4000)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_16; uint8_t* data (0x0)
	}, ; 16
	%struct.CompressedAssemblyDescriptor {
		i32 13824, ; uint32_t uncompressed_file_size (0x3600)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_17; uint8_t* data (0x0)
	}, ; 17
	%struct.CompressedAssemblyDescriptor {
		i32 363008, ; uint32_t uncompressed_file_size (0x58a00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_18; uint8_t* data (0x0)
	}, ; 18
	%struct.CompressedAssemblyDescriptor {
		i32 18944, ; uint32_t uncompressed_file_size (0x4a00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_19; uint8_t* data (0x0)
	}, ; 19
	%struct.CompressedAssemblyDescriptor {
		i32 23552, ; uint32_t uncompressed_file_size (0x5c00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_20; uint8_t* data (0x0)
	}, ; 20
	%struct.CompressedAssemblyDescriptor {
		i32 65536, ; uint32_t uncompressed_file_size (0x10000)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_21; uint8_t* data (0x0)
	}, ; 21
	%struct.CompressedAssemblyDescriptor {
		i32 81408, ; uint32_t uncompressed_file_size (0x13e00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_22; uint8_t* data (0x0)
	}, ; 22
	%struct.CompressedAssemblyDescriptor {
		i32 136192, ; uint32_t uncompressed_file_size (0x21400)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_23; uint8_t* data (0x0)
	}, ; 23
	%struct.CompressedAssemblyDescriptor {
		i32 5632, ; uint32_t uncompressed_file_size (0x1600)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_24; uint8_t* data (0x0)
	}, ; 24
	%struct.CompressedAssemblyDescriptor {
		i32 8704, ; uint32_t uncompressed_file_size (0x2200)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_25; uint8_t* data (0x0)
	}, ; 25
	%struct.CompressedAssemblyDescriptor {
		i32 5120, ; uint32_t uncompressed_file_size (0x1400)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_26; uint8_t* data (0x0)
	}, ; 26
	%struct.CompressedAssemblyDescriptor {
		i32 69120, ; uint32_t uncompressed_file_size (0x10e00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_27; uint8_t* data (0x0)
	}, ; 27
	%struct.CompressedAssemblyDescriptor {
		i32 8192, ; uint32_t uncompressed_file_size (0x2000)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_28; uint8_t* data (0x0)
	}, ; 28
	%struct.CompressedAssemblyDescriptor {
		i32 7680, ; uint32_t uncompressed_file_size (0x1e00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_29; uint8_t* data (0x0)
	}, ; 29
	%struct.CompressedAssemblyDescriptor {
		i32 162304, ; uint32_t uncompressed_file_size (0x27a00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_30; uint8_t* data (0x0)
	}, ; 30
	%struct.CompressedAssemblyDescriptor {
		i32 19968, ; uint32_t uncompressed_file_size (0x4e00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_31; uint8_t* data (0x0)
	}, ; 31
	%struct.CompressedAssemblyDescriptor {
		i32 4096, ; uint32_t uncompressed_file_size (0x1000)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_32; uint8_t* data (0x0)
	}, ; 32
	%struct.CompressedAssemblyDescriptor {
		i32 10752, ; uint32_t uncompressed_file_size (0x2a00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_33; uint8_t* data (0x0)
	}, ; 33
	%struct.CompressedAssemblyDescriptor {
		i32 4096, ; uint32_t uncompressed_file_size (0x1000)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_34; uint8_t* data (0x0)
	}, ; 34
	%struct.CompressedAssemblyDescriptor {
		i32 1700864, ; uint32_t uncompressed_file_size (0x19f400)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_35; uint8_t* data (0x0)
	}, ; 35
	%struct.CompressedAssemblyDescriptor {
		i32 2560, ; uint32_t uncompressed_file_size (0xa00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_36; uint8_t* data (0x0)
	}, ; 36
	%struct.CompressedAssemblyDescriptor {
		i32 18944, ; uint32_t uncompressed_file_size (0x4a00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_37; uint8_t* data (0x0)
	}, ; 37
	%struct.CompressedAssemblyDescriptor {
		i32 14848, ; uint32_t uncompressed_file_size (0x3a00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_38; uint8_t* data (0x0)
	}, ; 38
	%struct.CompressedAssemblyDescriptor {
		i32 101376, ; uint32_t uncompressed_file_size (0x18c00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_39; uint8_t* data (0x0)
	}, ; 39
	%struct.CompressedAssemblyDescriptor {
		i32 1607680, ; uint32_t uncompressed_file_size (0x188800)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_40; uint8_t* data (0x0)
	}, ; 40
	%struct.CompressedAssemblyDescriptor {
		i32 56320, ; uint32_t uncompressed_file_size (0xdc00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_41; uint8_t* data (0x0)
	}, ; 41
	%struct.CompressedAssemblyDescriptor {
		i32 31232, ; uint32_t uncompressed_file_size (0x7a00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_42; uint8_t* data (0x0)
	}, ; 42
	%struct.CompressedAssemblyDescriptor {
		i32 324096, ; uint32_t uncompressed_file_size (0x4f200)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_43; uint8_t* data (0x0)
	}, ; 43
	%struct.CompressedAssemblyDescriptor {
		i32 301056, ; uint32_t uncompressed_file_size (0x49800)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_44; uint8_t* data (0x0)
	}, ; 44
	%struct.CompressedAssemblyDescriptor {
		i32 18944, ; uint32_t uncompressed_file_size (0x4a00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_45; uint8_t* data (0x0)
	}, ; 45
	%struct.CompressedAssemblyDescriptor {
		i32 14336, ; uint32_t uncompressed_file_size (0x3800)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_46; uint8_t* data (0x0)
	}, ; 46
	%struct.CompressedAssemblyDescriptor {
		i32 101376, ; uint32_t uncompressed_file_size (0x18c00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_47; uint8_t* data (0x0)
	}, ; 47
	%struct.CompressedAssemblyDescriptor {
		i32 1592320, ; uint32_t uncompressed_file_size (0x184c00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_48; uint8_t* data (0x0)
	}, ; 48
	%struct.CompressedAssemblyDescriptor {
		i32 56320, ; uint32_t uncompressed_file_size (0xdc00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_49; uint8_t* data (0x0)
	}, ; 49
	%struct.CompressedAssemblyDescriptor {
		i32 28160, ; uint32_t uncompressed_file_size (0x6e00)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_50; uint8_t* data (0x0)
	}, ; 50
	%struct.CompressedAssemblyDescriptor {
		i32 324608, ; uint32_t uncompressed_file_size (0x4f400)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_51; uint8_t* data (0x0)
	}, ; 51
	%struct.CompressedAssemblyDescriptor {
		i32 300544, ; uint32_t uncompressed_file_size (0x49600)
		i8 0, ; bool loaded
		ptr @__compressedAssemblyData_52; uint8_t* data (0x0)
	} ; 52
], align 8

@__compressedAssemblyData_0 = internal dso_local global [147968 x i8] zeroinitializer, align 1
@__compressedAssemblyData_1 = internal dso_local global [19016 x i8] zeroinitializer, align 1
@__compressedAssemblyData_2 = internal dso_local global [599552 x i8] zeroinitializer, align 1
@__compressedAssemblyData_3 = internal dso_local global [11264 x i8] zeroinitializer, align 1
@__compressedAssemblyData_4 = internal dso_local global [7680 x i8] zeroinitializer, align 1
@__compressedAssemblyData_5 = internal dso_local global [9216 x i8] zeroinitializer, align 1
@__compressedAssemblyData_6 = internal dso_local global [5120 x i8] zeroinitializer, align 1
@__compressedAssemblyData_7 = internal dso_local global [10752 x i8] zeroinitializer, align 1
@__compressedAssemblyData_8 = internal dso_local global [15360 x i8] zeroinitializer, align 1
@__compressedAssemblyData_9 = internal dso_local global [48128 x i8] zeroinitializer, align 1
@__compressedAssemblyData_10 = internal dso_local global [27136 x i8] zeroinitializer, align 1
@__compressedAssemblyData_11 = internal dso_local global [4608 x i8] zeroinitializer, align 1
@__compressedAssemblyData_12 = internal dso_local global [60416 x i8] zeroinitializer, align 1
@__compressedAssemblyData_13 = internal dso_local global [19968 x i8] zeroinitializer, align 1
@__compressedAssemblyData_14 = internal dso_local global [30720 x i8] zeroinitializer, align 1
@__compressedAssemblyData_15 = internal dso_local global [20480 x i8] zeroinitializer, align 1
@__compressedAssemblyData_16 = internal dso_local global [16384 x i8] zeroinitializer, align 1
@__compressedAssemblyData_17 = internal dso_local global [13824 x i8] zeroinitializer, align 1
@__compressedAssemblyData_18 = internal dso_local global [363008 x i8] zeroinitializer, align 1
@__compressedAssemblyData_19 = internal dso_local global [18944 x i8] zeroinitializer, align 1
@__compressedAssemblyData_20 = internal dso_local global [23552 x i8] zeroinitializer, align 1
@__compressedAssemblyData_21 = internal dso_local global [65536 x i8] zeroinitializer, align 1
@__compressedAssemblyData_22 = internal dso_local global [81408 x i8] zeroinitializer, align 1
@__compressedAssemblyData_23 = internal dso_local global [136192 x i8] zeroinitializer, align 1
@__compressedAssemblyData_24 = internal dso_local global [5632 x i8] zeroinitializer, align 1
@__compressedAssemblyData_25 = internal dso_local global [8704 x i8] zeroinitializer, align 1
@__compressedAssemblyData_26 = internal dso_local global [5120 x i8] zeroinitializer, align 1
@__compressedAssemblyData_27 = internal dso_local global [69120 x i8] zeroinitializer, align 1
@__compressedAssemblyData_28 = internal dso_local global [8192 x i8] zeroinitializer, align 1
@__compressedAssemblyData_29 = internal dso_local global [7680 x i8] zeroinitializer, align 1
@__compressedAssemblyData_30 = internal dso_local global [162304 x i8] zeroinitializer, align 1
@__compressedAssemblyData_31 = internal dso_local global [19968 x i8] zeroinitializer, align 1
@__compressedAssemblyData_32 = internal dso_local global [4096 x i8] zeroinitializer, align 1
@__compressedAssemblyData_33 = internal dso_local global [10752 x i8] zeroinitializer, align 1
@__compressedAssemblyData_34 = internal dso_local global [4096 x i8] zeroinitializer, align 1
@__compressedAssemblyData_35 = internal dso_local global [1700864 x i8] zeroinitializer, align 1
@__compressedAssemblyData_36 = internal dso_local global [2560 x i8] zeroinitializer, align 1
@__compressedAssemblyData_37 = internal dso_local global [18944 x i8] zeroinitializer, align 1
@__compressedAssemblyData_38 = internal dso_local global [14848 x i8] zeroinitializer, align 1
@__compressedAssemblyData_39 = internal dso_local global [101376 x i8] zeroinitializer, align 1
@__compressedAssemblyData_40 = internal dso_local global [1607680 x i8] zeroinitializer, align 1
@__compressedAssemblyData_41 = internal dso_local global [56320 x i8] zeroinitializer, align 1
@__compressedAssemblyData_42 = internal dso_local global [31232 x i8] zeroinitializer, align 1
@__compressedAssemblyData_43 = internal dso_local global [324096 x i8] zeroinitializer, align 1
@__compressedAssemblyData_44 = internal dso_local global [301056 x i8] zeroinitializer, align 1
@__compressedAssemblyData_45 = internal dso_local global [18944 x i8] zeroinitializer, align 1
@__compressedAssemblyData_46 = internal dso_local global [14336 x i8] zeroinitializer, align 1
@__compressedAssemblyData_47 = internal dso_local global [101376 x i8] zeroinitializer, align 1
@__compressedAssemblyData_48 = internal dso_local global [1592320 x i8] zeroinitializer, align 1
@__compressedAssemblyData_49 = internal dso_local global [56320 x i8] zeroinitializer, align 1
@__compressedAssemblyData_50 = internal dso_local global [28160 x i8] zeroinitializer, align 1
@__compressedAssemblyData_51 = internal dso_local global [324608 x i8] zeroinitializer, align 1
@__compressedAssemblyData_52 = internal dso_local global [300544 x i8] zeroinitializer, align 1

; Metadata
!llvm.module.flags = !{!0, !1, !7, !8, !9, !10}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!llvm.ident = !{!2}
!2 = !{!"Xamarin.Android remotes/origin/release/8.0.4xx @ 82d8938cf80f6d5fa6c28529ddfbdb753d805ab4"}
!3 = !{!4, !4, i64 0}
!4 = !{!"any pointer", !5, i64 0}
!5 = !{!"omnipotent char", !6, i64 0}
!6 = !{!"Simple C++ TBAA"}
!7 = !{i32 1, !"branch-target-enforcement", i32 0}
!8 = !{i32 1, !"sign-return-address", i32 0}
!9 = !{i32 1, !"sign-return-address-all", i32 0}
!10 = !{i32 1, !"sign-return-address-with-bkey", i32 0}
