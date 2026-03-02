

using System;
using System.IO;

namespace SmartPackager
{
    using ByteStack;

    public static partial class Packager
    {
        #region Create
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1> Create<T1>()
        {
            return new M<T1>(GetMethod<T1>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2> Create<T1, T2>()
        {
            return new M<T1, T2>(GetMethod<T1>(), GetMethod<T2>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3> Create<T1, T2, T3>()
        {
            return new M<T1, T2, T3>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4> Create<T1, T2, T3, T4>()
        {
            return new M<T1, T2, T3, T4>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5> Create<T1, T2, T3, T4, T5>()
        {
            return new M<T1, T2, T3, T4, T5>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6> Create<T1, T2, T3, T4, T5, T6>()
        {
            return new M<T1, T2, T3, T4, T5, T6>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7> Create<T1, T2, T3, T4, T5, T6, T7>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8> Create<T1, T2, T3, T4, T5, T6, T7, T8>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>(), GetMethod<T22>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>(), GetMethod<T22>(), GetMethod<T23>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>(), GetMethod<T22>(), GetMethod<T23>(), GetMethod<T24>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>(), GetMethod<T22>(), GetMethod<T23>(), GetMethod<T24>(), GetMethod<T25>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>(), GetMethod<T22>(), GetMethod<T23>(), GetMethod<T24>(), GetMethod<T25>(), GetMethod<T26>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>(), GetMethod<T22>(), GetMethod<T23>(), GetMethod<T24>(), GetMethod<T25>(), GetMethod<T26>(), GetMethod<T27>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>(), GetMethod<T22>(), GetMethod<T23>(), GetMethod<T24>(), GetMethod<T25>(), GetMethod<T26>(), GetMethod<T27>(), GetMethod<T28>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>(), GetMethod<T22>(), GetMethod<T23>(), GetMethod<T24>(), GetMethod<T25>(), GetMethod<T26>(), GetMethod<T27>(), GetMethod<T28>(), GetMethod<T29>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>(), GetMethod<T22>(), GetMethod<T23>(), GetMethod<T24>(), GetMethod<T25>(), GetMethod<T26>(), GetMethod<T27>(), GetMethod<T28>(), GetMethod<T29>(), GetMethod<T30>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>(), GetMethod<T22>(), GetMethod<T23>(), GetMethod<T24>(), GetMethod<T25>(), GetMethod<T26>(), GetMethod<T27>(), GetMethod<T28>(), GetMethod<T29>(), GetMethod<T30>(), GetMethod<T31>());
        }
        
        /// <summary>
        /// Создает упаковщик для выбранного набора типов
        /// </summary>
        /// <returns>packer</returns>
        public static M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32> Create<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32>()
        {
            return new M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32>(GetMethod<T1>(), GetMethod<T2>(), GetMethod<T3>(), GetMethod<T4>(), GetMethod<T5>(), GetMethod<T6>(), GetMethod<T7>(), GetMethod<T8>(), GetMethod<T9>(), GetMethod<T10>(), GetMethod<T11>(), GetMethod<T12>(), GetMethod<T13>(), GetMethod<T14>(), GetMethod<T15>(), GetMethod<T16>(), GetMethod<T17>(), GetMethod<T18>(), GetMethod<T19>(), GetMethod<T20>(), GetMethod<T21>(), GetMethod<T22>(), GetMethod<T23>(), GetMethod<T24>(), GetMethod<T25>(), GetMethod<T26>(), GetMethod<T27>(), GetMethod<T28>(), GetMethod<T29>(), GetMethod<T30>(), GetMethod<T31>(), GetMethod<T32>());
        }
        #endregion

        #region M1
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1>
        {
            private readonly IPackagerMethod<T1> Ipm1;

            internal M(
                IPackagerMethod<T1> ipm1)
            {
                Ipm1 = ipm1;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1)
            {
                byte[] destination = new byte[CalcNeedSize(t1)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1)
            {
                T1 t1_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                }
                t1 = t1_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1)
            {
                T1 t1_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                t1 = t1_;
            }
        }
        #endregion
        #region M2
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                }
                t1 = t1_;
                t2 = t2_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                t1 = t1_;
                t2 = t2_;
            }
        }
        #endregion
        #region M3
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
            }
        }
        #endregion
        #region M4
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
            }
        }
        #endregion
        #region M5
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
            }
        }
        #endregion
        #region M6
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
            }
        }
        #endregion
        #region M7
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
            }
        }
        #endregion
        #region M8
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
            }
        }
        #endregion
        #region M9
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
            }
        }
        #endregion
        #region M10
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
            }
        }
        #endregion
        #region M11
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
            }
        }
        #endregion
        #region M12
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
            }
        }
        #endregion
        #region M13
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
            }
        }
        #endregion
        #region M14
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
            }
        }
        #endregion
        #region M15
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
            }
        }
        #endregion
        #region M16
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
            }
        }
        #endregion
        #region M17
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
            }
        }
        #endregion
        #region M18
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
            }
        }
        #endregion
        #region M19
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
            }
        }
        #endregion
        #region M20
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
            }
        }
        #endregion
        #region M21
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
            }
        }
        #endregion
        #region M22
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;
            private readonly IPackagerMethod<T22> Ipm22;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21,
                IPackagerMethod<T22> ipm22)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
                Ipm22 = ipm22;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                Ipm22.GetSize(ref meter, t22);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21, t22)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
            }
        }
        #endregion
        #region M23
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;
            private readonly IPackagerMethod<T22> Ipm22;
            private readonly IPackagerMethod<T23> Ipm23;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21,
                IPackagerMethod<T22> ipm22,
                IPackagerMethod<T23> ipm23)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
                Ipm22 = ipm22;
                Ipm23 = ipm23;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                Ipm22.GetSize(ref meter, t22);
                Ipm23.GetSize(ref meter, t23);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21, t22, t23)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
            }
        }
        #endregion
        #region M24
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;
            private readonly IPackagerMethod<T22> Ipm22;
            private readonly IPackagerMethod<T23> Ipm23;
            private readonly IPackagerMethod<T24> Ipm24;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21,
                IPackagerMethod<T22> ipm22,
                IPackagerMethod<T23> ipm23,
                IPackagerMethod<T24> ipm24)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
                Ipm22 = ipm22;
                Ipm23 = ipm23;
                Ipm24 = ipm24;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                Ipm22.GetSize(ref meter, t22);
                Ipm23.GetSize(ref meter, t23);
                Ipm24.GetSize(ref meter, t24);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21, t22, t23, t24)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
            }
        }
        #endregion
        #region M25
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;
            private readonly IPackagerMethod<T22> Ipm22;
            private readonly IPackagerMethod<T23> Ipm23;
            private readonly IPackagerMethod<T24> Ipm24;
            private readonly IPackagerMethod<T25> Ipm25;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21,
                IPackagerMethod<T22> ipm22,
                IPackagerMethod<T23> ipm23,
                IPackagerMethod<T24> ipm24,
                IPackagerMethod<T25> ipm25)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
                Ipm22 = ipm22;
                Ipm23 = ipm23;
                Ipm24 = ipm24;
                Ipm25 = ipm25;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                Ipm22.GetSize(ref meter, t22);
                Ipm23.GetSize(ref meter, t23);
                Ipm24.GetSize(ref meter, t24);
                Ipm25.GetSize(ref meter, t25);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21, t22, t23, t24, t25)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
            }
        }
        #endregion
        #region M26
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;
            private readonly IPackagerMethod<T22> Ipm22;
            private readonly IPackagerMethod<T23> Ipm23;
            private readonly IPackagerMethod<T24> Ipm24;
            private readonly IPackagerMethod<T25> Ipm25;
            private readonly IPackagerMethod<T26> Ipm26;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21,
                IPackagerMethod<T22> ipm22,
                IPackagerMethod<T23> ipm23,
                IPackagerMethod<T24> ipm24,
                IPackagerMethod<T25> ipm25,
                IPackagerMethod<T26> ipm26)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
                Ipm22 = ipm22;
                Ipm23 = ipm23;
                Ipm24 = ipm24;
                Ipm25 = ipm25;
                Ipm26 = ipm26;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                Ipm22.GetSize(ref meter, t22);
                Ipm23.GetSize(ref meter, t23);
                Ipm24.GetSize(ref meter, t24);
                Ipm25.GetSize(ref meter, t25);
                Ipm26.GetSize(ref meter, t26);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21, t22, t23, t24, t25, t26)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
            }
        }
        #endregion
        #region M27
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;
            private readonly IPackagerMethod<T22> Ipm22;
            private readonly IPackagerMethod<T23> Ipm23;
            private readonly IPackagerMethod<T24> Ipm24;
            private readonly IPackagerMethod<T25> Ipm25;
            private readonly IPackagerMethod<T26> Ipm26;
            private readonly IPackagerMethod<T27> Ipm27;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21,
                IPackagerMethod<T22> ipm22,
                IPackagerMethod<T23> ipm23,
                IPackagerMethod<T24> ipm24,
                IPackagerMethod<T25> ipm25,
                IPackagerMethod<T26> ipm26,
                IPackagerMethod<T27> ipm27)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
                Ipm22 = ipm22;
                Ipm23 = ipm23;
                Ipm24 = ipm24;
                Ipm25 = ipm25;
                Ipm26 = ipm26;
                Ipm27 = ipm27;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                Ipm22.GetSize(ref meter, t22);
                Ipm23.GetSize(ref meter, t23);
                Ipm24.GetSize(ref meter, t24);
                Ipm25.GetSize(ref meter, t25);
                Ipm26.GetSize(ref meter, t26);
                Ipm27.GetSize(ref meter, t27);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21, t22, t23, t24, t25, t26, t27)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
            }
        }
        #endregion
        #region M28
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;
            private readonly IPackagerMethod<T22> Ipm22;
            private readonly IPackagerMethod<T23> Ipm23;
            private readonly IPackagerMethod<T24> Ipm24;
            private readonly IPackagerMethod<T25> Ipm25;
            private readonly IPackagerMethod<T26> Ipm26;
            private readonly IPackagerMethod<T27> Ipm27;
            private readonly IPackagerMethod<T28> Ipm28;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21,
                IPackagerMethod<T22> ipm22,
                IPackagerMethod<T23> ipm23,
                IPackagerMethod<T24> ipm24,
                IPackagerMethod<T25> ipm25,
                IPackagerMethod<T26> ipm26,
                IPackagerMethod<T27> ipm27,
                IPackagerMethod<T28> ipm28)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
                Ipm22 = ipm22;
                Ipm23 = ipm23;
                Ipm24 = ipm24;
                Ipm25 = ipm25;
                Ipm26 = ipm26;
                Ipm27 = ipm27;
                Ipm28 = ipm28;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                Ipm22.GetSize(ref meter, t22);
                Ipm23.GetSize(ref meter, t23);
                Ipm24.GetSize(ref meter, t24);
                Ipm25.GetSize(ref meter, t25);
                Ipm26.GetSize(ref meter, t26);
                Ipm27.GetSize(ref meter, t27);
                Ipm28.GetSize(ref meter, t28);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21, t22, t23, t24, t25, t26, t27, t28)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27, out T28 t28)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                T28 t28_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                    Ipm28.UnPack(ref reader, out t28_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
                t28 = t28_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27, out T28 t28)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                T28 t28_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                    Ipm28.UnPack(ref reader, out t28_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
                t28 = t28_;
            }
        }
        #endregion
        #region M29
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;
            private readonly IPackagerMethod<T22> Ipm22;
            private readonly IPackagerMethod<T23> Ipm23;
            private readonly IPackagerMethod<T24> Ipm24;
            private readonly IPackagerMethod<T25> Ipm25;
            private readonly IPackagerMethod<T26> Ipm26;
            private readonly IPackagerMethod<T27> Ipm27;
            private readonly IPackagerMethod<T28> Ipm28;
            private readonly IPackagerMethod<T29> Ipm29;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21,
                IPackagerMethod<T22> ipm22,
                IPackagerMethod<T23> ipm23,
                IPackagerMethod<T24> ipm24,
                IPackagerMethod<T25> ipm25,
                IPackagerMethod<T26> ipm26,
                IPackagerMethod<T27> ipm27,
                IPackagerMethod<T28> ipm28,
                IPackagerMethod<T29> ipm29)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
                Ipm22 = ipm22;
                Ipm23 = ipm23;
                Ipm24 = ipm24;
                Ipm25 = ipm25;
                Ipm26 = ipm26;
                Ipm27 = ipm27;
                Ipm28 = ipm28;
                Ipm29 = ipm29;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                Ipm22.GetSize(ref meter, t22);
                Ipm23.GetSize(ref meter, t23);
                Ipm24.GetSize(ref meter, t24);
                Ipm25.GetSize(ref meter, t25);
                Ipm26.GetSize(ref meter, t26);
                Ipm27.GetSize(ref meter, t27);
                Ipm28.GetSize(ref meter, t28);
                Ipm29.GetSize(ref meter, t29);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21, t22, t23, t24, t25, t26, t27, t28, t29)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27, out T28 t28, out T29 t29)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                T28 t28_ = default;
                T29 t29_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                    Ipm28.UnPack(ref reader, out t28_);
                    Ipm29.UnPack(ref reader, out t29_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
                t28 = t28_;
                t29 = t29_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27, out T28 t28, out T29 t29)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                T28 t28_ = default;
                T29 t29_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                    Ipm28.UnPack(ref reader, out t28_);
                    Ipm29.UnPack(ref reader, out t29_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
                t28 = t28_;
                t29 = t29_;
            }
        }
        #endregion
        #region M30
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;
            private readonly IPackagerMethod<T22> Ipm22;
            private readonly IPackagerMethod<T23> Ipm23;
            private readonly IPackagerMethod<T24> Ipm24;
            private readonly IPackagerMethod<T25> Ipm25;
            private readonly IPackagerMethod<T26> Ipm26;
            private readonly IPackagerMethod<T27> Ipm27;
            private readonly IPackagerMethod<T28> Ipm28;
            private readonly IPackagerMethod<T29> Ipm29;
            private readonly IPackagerMethod<T30> Ipm30;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21,
                IPackagerMethod<T22> ipm22,
                IPackagerMethod<T23> ipm23,
                IPackagerMethod<T24> ipm24,
                IPackagerMethod<T25> ipm25,
                IPackagerMethod<T26> ipm26,
                IPackagerMethod<T27> ipm27,
                IPackagerMethod<T28> ipm28,
                IPackagerMethod<T29> ipm29,
                IPackagerMethod<T30> ipm30)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
                Ipm22 = ipm22;
                Ipm23 = ipm23;
                Ipm24 = ipm24;
                Ipm25 = ipm25;
                Ipm26 = ipm26;
                Ipm27 = ipm27;
                Ipm28 = ipm28;
                Ipm29 = ipm29;
                Ipm30 = ipm30;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                Ipm22.GetSize(ref meter, t22);
                Ipm23.GetSize(ref meter, t23);
                Ipm24.GetSize(ref meter, t24);
                Ipm25.GetSize(ref meter, t25);
                Ipm26.GetSize(ref meter, t26);
                Ipm27.GetSize(ref meter, t27);
                Ipm28.GetSize(ref meter, t28);
                Ipm29.GetSize(ref meter, t29);
                Ipm30.GetSize(ref meter, t30);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
                    Ipm30.PackUP(ref writer, t30);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21, t22, t23, t24, t25, t26, t27, t28, t29, t30)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
                    Ipm30.PackUP(ref writer, t30);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27, out T28 t28, out T29 t29, out T30 t30)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                T28 t28_ = default;
                T29 t29_ = default;
                T30 t30_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                    Ipm28.UnPack(ref reader, out t28_);
                    Ipm29.UnPack(ref reader, out t29_);
                    Ipm30.UnPack(ref reader, out t30_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
                t28 = t28_;
                t29 = t29_;
                t30 = t30_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
                    Ipm30.PackUP(ref writer, t30);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27, out T28 t28, out T29 t29, out T30 t30)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                T28 t28_ = default;
                T29 t29_ = default;
                T30 t30_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                    Ipm28.UnPack(ref reader, out t28_);
                    Ipm29.UnPack(ref reader, out t29_);
                    Ipm30.UnPack(ref reader, out t30_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
                t28 = t28_;
                t29 = t29_;
                t30 = t30_;
            }
        }
        #endregion
        #region M31
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;
            private readonly IPackagerMethod<T22> Ipm22;
            private readonly IPackagerMethod<T23> Ipm23;
            private readonly IPackagerMethod<T24> Ipm24;
            private readonly IPackagerMethod<T25> Ipm25;
            private readonly IPackagerMethod<T26> Ipm26;
            private readonly IPackagerMethod<T27> Ipm27;
            private readonly IPackagerMethod<T28> Ipm28;
            private readonly IPackagerMethod<T29> Ipm29;
            private readonly IPackagerMethod<T30> Ipm30;
            private readonly IPackagerMethod<T31> Ipm31;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21,
                IPackagerMethod<T22> ipm22,
                IPackagerMethod<T23> ipm23,
                IPackagerMethod<T24> ipm24,
                IPackagerMethod<T25> ipm25,
                IPackagerMethod<T26> ipm26,
                IPackagerMethod<T27> ipm27,
                IPackagerMethod<T28> ipm28,
                IPackagerMethod<T29> ipm29,
                IPackagerMethod<T30> ipm30,
                IPackagerMethod<T31> ipm31)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
                Ipm22 = ipm22;
                Ipm23 = ipm23;
                Ipm24 = ipm24;
                Ipm25 = ipm25;
                Ipm26 = ipm26;
                Ipm27 = ipm27;
                Ipm28 = ipm28;
                Ipm29 = ipm29;
                Ipm30 = ipm30;
                Ipm31 = ipm31;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30, T31 t31)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                Ipm22.GetSize(ref meter, t22);
                Ipm23.GetSize(ref meter, t23);
                Ipm24.GetSize(ref meter, t24);
                Ipm25.GetSize(ref meter, t25);
                Ipm26.GetSize(ref meter, t26);
                Ipm27.GetSize(ref meter, t27);
                Ipm28.GetSize(ref meter, t28);
                Ipm29.GetSize(ref meter, t29);
                Ipm30.GetSize(ref meter, t30);
                Ipm31.GetSize(ref meter, t31);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30, T31 t31)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
                    Ipm30.PackUP(ref writer, t30);
                    Ipm31.PackUP(ref writer, t31);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30, T31 t31)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21, t22, t23, t24, t25, t26, t27, t28, t29, t30, t31)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
                    Ipm30.PackUP(ref writer, t30);
                    Ipm31.PackUP(ref writer, t31);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27, out T28 t28, out T29 t29, out T30 t30, out T31 t31)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                T28 t28_ = default;
                T29 t29_ = default;
                T30 t30_ = default;
                T31 t31_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                    Ipm28.UnPack(ref reader, out t28_);
                    Ipm29.UnPack(ref reader, out t29_);
                    Ipm30.UnPack(ref reader, out t30_);
                    Ipm31.UnPack(ref reader, out t31_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
                t28 = t28_;
                t29 = t29_;
                t30 = t30_;
                t31 = t31_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30, T31 t31)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
                    Ipm30.PackUP(ref writer, t30);
                    Ipm31.PackUP(ref writer, t31);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27, out T28 t28, out T29 t29, out T30 t30, out T31 t31)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                T28 t28_ = default;
                T29 t29_ = default;
                T30 t30_ = default;
                T31 t31_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                    Ipm28.UnPack(ref reader, out t28_);
                    Ipm29.UnPack(ref reader, out t29_);
                    Ipm30.UnPack(ref reader, out t30_);
                    Ipm31.UnPack(ref reader, out t31_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
                t28 = t28_;
                t29 = t29_;
                t30 = t30_;
                t31 = t31_;
            }
        }
        #endregion
        #region M32
        /// <summary>
        /// Класс для упаковки / распаковки
        /// </summary>
        public class M<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32>
        {
            private readonly IPackagerMethod<T1> Ipm1;
            private readonly IPackagerMethod<T2> Ipm2;
            private readonly IPackagerMethod<T3> Ipm3;
            private readonly IPackagerMethod<T4> Ipm4;
            private readonly IPackagerMethod<T5> Ipm5;
            private readonly IPackagerMethod<T6> Ipm6;
            private readonly IPackagerMethod<T7> Ipm7;
            private readonly IPackagerMethod<T8> Ipm8;
            private readonly IPackagerMethod<T9> Ipm9;
            private readonly IPackagerMethod<T10> Ipm10;
            private readonly IPackagerMethod<T11> Ipm11;
            private readonly IPackagerMethod<T12> Ipm12;
            private readonly IPackagerMethod<T13> Ipm13;
            private readonly IPackagerMethod<T14> Ipm14;
            private readonly IPackagerMethod<T15> Ipm15;
            private readonly IPackagerMethod<T16> Ipm16;
            private readonly IPackagerMethod<T17> Ipm17;
            private readonly IPackagerMethod<T18> Ipm18;
            private readonly IPackagerMethod<T19> Ipm19;
            private readonly IPackagerMethod<T20> Ipm20;
            private readonly IPackagerMethod<T21> Ipm21;
            private readonly IPackagerMethod<T22> Ipm22;
            private readonly IPackagerMethod<T23> Ipm23;
            private readonly IPackagerMethod<T24> Ipm24;
            private readonly IPackagerMethod<T25> Ipm25;
            private readonly IPackagerMethod<T26> Ipm26;
            private readonly IPackagerMethod<T27> Ipm27;
            private readonly IPackagerMethod<T28> Ipm28;
            private readonly IPackagerMethod<T29> Ipm29;
            private readonly IPackagerMethod<T30> Ipm30;
            private readonly IPackagerMethod<T31> Ipm31;
            private readonly IPackagerMethod<T32> Ipm32;

            internal M(
                IPackagerMethod<T1> ipm1,
                IPackagerMethod<T2> ipm2,
                IPackagerMethod<T3> ipm3,
                IPackagerMethod<T4> ipm4,
                IPackagerMethod<T5> ipm5,
                IPackagerMethod<T6> ipm6,
                IPackagerMethod<T7> ipm7,
                IPackagerMethod<T8> ipm8,
                IPackagerMethod<T9> ipm9,
                IPackagerMethod<T10> ipm10,
                IPackagerMethod<T11> ipm11,
                IPackagerMethod<T12> ipm12,
                IPackagerMethod<T13> ipm13,
                IPackagerMethod<T14> ipm14,
                IPackagerMethod<T15> ipm15,
                IPackagerMethod<T16> ipm16,
                IPackagerMethod<T17> ipm17,
                IPackagerMethod<T18> ipm18,
                IPackagerMethod<T19> ipm19,
                IPackagerMethod<T20> ipm20,
                IPackagerMethod<T21> ipm21,
                IPackagerMethod<T22> ipm22,
                IPackagerMethod<T23> ipm23,
                IPackagerMethod<T24> ipm24,
                IPackagerMethod<T25> ipm25,
                IPackagerMethod<T26> ipm26,
                IPackagerMethod<T27> ipm27,
                IPackagerMethod<T28> ipm28,
                IPackagerMethod<T29> ipm29,
                IPackagerMethod<T30> ipm30,
                IPackagerMethod<T31> ipm31,
                IPackagerMethod<T32> ipm32)
            {
                Ipm1 = ipm1;
                Ipm2 = ipm2;
                Ipm3 = ipm3;
                Ipm4 = ipm4;
                Ipm5 = ipm5;
                Ipm6 = ipm6;
                Ipm7 = ipm7;
                Ipm8 = ipm8;
                Ipm9 = ipm9;
                Ipm10 = ipm10;
                Ipm11 = ipm11;
                Ipm12 = ipm12;
                Ipm13 = ipm13;
                Ipm14 = ipm14;
                Ipm15 = ipm15;
                Ipm16 = ipm16;
                Ipm17 = ipm17;
                Ipm18 = ipm18;
                Ipm19 = ipm19;
                Ipm20 = ipm20;
                Ipm21 = ipm21;
                Ipm22 = ipm22;
                Ipm23 = ipm23;
                Ipm24 = ipm24;
                Ipm25 = ipm25;
                Ipm26 = ipm26;
                Ipm27 = ipm27;
                Ipm28 = ipm28;
                Ipm29 = ipm29;
                Ipm30 = ipm30;
                Ipm31 = ipm31;
                Ipm32 = ipm32;
            }
            /// <summary>
            /// Вычисляет необходимый размер массива для упаковки
            /// </summary>
            /// <returns></returns>
            public int CalcNeedSize(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30, T31 t31, T32 t32)
            {
                StackMeter meter = new StackMeter();
                Ipm1.GetSize(ref meter, t1);
                Ipm2.GetSize(ref meter, t2);
                Ipm3.GetSize(ref meter, t3);
                Ipm4.GetSize(ref meter, t4);
                Ipm5.GetSize(ref meter, t5);
                Ipm6.GetSize(ref meter, t6);
                Ipm7.GetSize(ref meter, t7);
                Ipm8.GetSize(ref meter, t8);
                Ipm9.GetSize(ref meter, t9);
                Ipm10.GetSize(ref meter, t10);
                Ipm11.GetSize(ref meter, t11);
                Ipm12.GetSize(ref meter, t12);
                Ipm13.GetSize(ref meter, t13);
                Ipm14.GetSize(ref meter, t14);
                Ipm15.GetSize(ref meter, t15);
                Ipm16.GetSize(ref meter, t16);
                Ipm17.GetSize(ref meter, t17);
                Ipm18.GetSize(ref meter, t18);
                Ipm19.GetSize(ref meter, t19);
                Ipm20.GetSize(ref meter, t20);
                Ipm21.GetSize(ref meter, t21);
                Ipm22.GetSize(ref meter, t22);
                Ipm23.GetSize(ref meter, t23);
                Ipm24.GetSize(ref meter, t24);
                Ipm25.GetSize(ref meter, t25);
                Ipm26.GetSize(ref meter, t26);
                Ipm27.GetSize(ref meter, t27);
                Ipm28.GetSize(ref meter, t28);
                Ipm29.GetSize(ref meter, t29);
                Ipm30.GetSize(ref meter, t30);
                Ipm31.GetSize(ref meter, t31);
                Ipm32.GetSize(ref meter, t32);
                return meter.GetCalcLengthInt();
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe void PackUP(byte[] destination, int offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30, T31 t31, T32 t32)
            {
                int __length = destination.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
                    Ipm30.PackUP(ref writer, t30);
                    Ipm31.PackUP(ref writer, t31);
                    Ipm32.PackUP(ref writer, t32);
                }
            }
            /// <summary>
            /// Упаковывает данные в массив
            /// </summary>
            public unsafe byte[] PackUP(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30, T31 t31, T32 t32)
            {
                byte[] destination = new byte[CalcNeedSize(t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15, t16, t17, t18, t19, t20, t21, t22, t23, t24, t25, t26, t27, t28, t29, t30, t31, t32)];
                fixed (byte* __buf = destination)
                {
                    StackWriter writer = new StackWriter(UnsafeArray.Create(__buf, destination.Length));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
                    Ipm30.PackUP(ref writer, t30);
                    Ipm31.PackUP(ref writer, t31);
                    Ipm32.PackUP(ref writer, t32);
                }
                return destination;
            }
            /// <summary>
            /// Распаковывает данные из массива
            /// </summary>
            public unsafe void UnPack(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27, out T28 t28, out T29 t29, out T30 t30, out T31 t31, out T32 t32)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                T28 t28_ = default;
                T29 t29_ = default;
                T30 t30_ = default;
                T31 t31_ = default;
                T32 t32_ = default;
                int __length = source.Length - offset;
                if (__length < 1) throw new ArgumentOutOfRangeException(nameof(offset));
                fixed (byte* __buf = source)
                {
                    StackReader reader = new StackReader(UnsafeArray.Create(__buf + offset, __length));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                    Ipm28.UnPack(ref reader, out t28_);
                    Ipm29.UnPack(ref reader, out t29_);
                    Ipm30.UnPack(ref reader, out t30_);
                    Ipm31.UnPack(ref reader, out t31_);
                    Ipm32.UnPack(ref reader, out t32_);
                }
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
                t28 = t28_;
                t29 = t29_;
                t30 = t30_;
                t31 = t31_;
                t32 = t32_;
            }
            /// <summary>
            /// Упаковывает данные в поток
            /// </summary>
            public void PackUP(Stream destination, long offset, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8, T9 t9, T10 t10, T11 t11, T12 t12, T13 t13, T14 t14, T15 t15, T16 t16, T17 t17, T18 t18, T19 t19, T20 t20, T21 t21, T22 t22, T23 t23, T24 t24, T25 t25, T26 t26, T27 t27, T28 t28, T29 t29, T30 t30, T31 t31, T32 t32)
            {
                StackWriter writer = new StackWriter(new UnsafeStream(destination, offset));
                    Ipm1.PackUP(ref writer, t1);
                    Ipm2.PackUP(ref writer, t2);
                    Ipm3.PackUP(ref writer, t3);
                    Ipm4.PackUP(ref writer, t4);
                    Ipm5.PackUP(ref writer, t5);
                    Ipm6.PackUP(ref writer, t6);
                    Ipm7.PackUP(ref writer, t7);
                    Ipm8.PackUP(ref writer, t8);
                    Ipm9.PackUP(ref writer, t9);
                    Ipm10.PackUP(ref writer, t10);
                    Ipm11.PackUP(ref writer, t11);
                    Ipm12.PackUP(ref writer, t12);
                    Ipm13.PackUP(ref writer, t13);
                    Ipm14.PackUP(ref writer, t14);
                    Ipm15.PackUP(ref writer, t15);
                    Ipm16.PackUP(ref writer, t16);
                    Ipm17.PackUP(ref writer, t17);
                    Ipm18.PackUP(ref writer, t18);
                    Ipm19.PackUP(ref writer, t19);
                    Ipm20.PackUP(ref writer, t20);
                    Ipm21.PackUP(ref writer, t21);
                    Ipm22.PackUP(ref writer, t22);
                    Ipm23.PackUP(ref writer, t23);
                    Ipm24.PackUP(ref writer, t24);
                    Ipm25.PackUP(ref writer, t25);
                    Ipm26.PackUP(ref writer, t26);
                    Ipm27.PackUP(ref writer, t27);
                    Ipm28.PackUP(ref writer, t28);
                    Ipm29.PackUP(ref writer, t29);
                    Ipm30.PackUP(ref writer, t30);
                    Ipm31.PackUP(ref writer, t31);
                    Ipm32.PackUP(ref writer, t32);
            }
            /// <summary>
            /// Распаковывает данные из потока
            /// </summary>
            public void UnPack(Stream source, long offset, out T1 t1, out T2 t2, out T3 t3, out T4 t4, out T5 t5, out T6 t6, out T7 t7, out T8 t8, out T9 t9, out T10 t10, out T11 t11, out T12 t12, out T13 t13, out T14 t14, out T15 t15, out T16 t16, out T17 t17, out T18 t18, out T19 t19, out T20 t20, out T21 t21, out T22 t22, out T23 t23, out T24 t24, out T25 t25, out T26 t26, out T27 t27, out T28 t28, out T29 t29, out T30 t30, out T31 t31, out T32 t32)
            {
                T1 t1_ = default;
                T2 t2_ = default;
                T3 t3_ = default;
                T4 t4_ = default;
                T5 t5_ = default;
                T6 t6_ = default;
                T7 t7_ = default;
                T8 t8_ = default;
                T9 t9_ = default;
                T10 t10_ = default;
                T11 t11_ = default;
                T12 t12_ = default;
                T13 t13_ = default;
                T14 t14_ = default;
                T15 t15_ = default;
                T16 t16_ = default;
                T17 t17_ = default;
                T18 t18_ = default;
                T19 t19_ = default;
                T20 t20_ = default;
                T21 t21_ = default;
                T22 t22_ = default;
                T23 t23_ = default;
                T24 t24_ = default;
                T25 t25_ = default;
                T26 t26_ = default;
                T27 t27_ = default;
                T28 t28_ = default;
                T29 t29_ = default;
                T30 t30_ = default;
                T31 t31_ = default;
                T32 t32_ = default;
                StackReader reader = new StackReader(new UnsafeStream(source, offset));
                    Ipm1.UnPack(ref reader, out t1_);
                    Ipm2.UnPack(ref reader, out t2_);
                    Ipm3.UnPack(ref reader, out t3_);
                    Ipm4.UnPack(ref reader, out t4_);
                    Ipm5.UnPack(ref reader, out t5_);
                    Ipm6.UnPack(ref reader, out t6_);
                    Ipm7.UnPack(ref reader, out t7_);
                    Ipm8.UnPack(ref reader, out t8_);
                    Ipm9.UnPack(ref reader, out t9_);
                    Ipm10.UnPack(ref reader, out t10_);
                    Ipm11.UnPack(ref reader, out t11_);
                    Ipm12.UnPack(ref reader, out t12_);
                    Ipm13.UnPack(ref reader, out t13_);
                    Ipm14.UnPack(ref reader, out t14_);
                    Ipm15.UnPack(ref reader, out t15_);
                    Ipm16.UnPack(ref reader, out t16_);
                    Ipm17.UnPack(ref reader, out t17_);
                    Ipm18.UnPack(ref reader, out t18_);
                    Ipm19.UnPack(ref reader, out t19_);
                    Ipm20.UnPack(ref reader, out t20_);
                    Ipm21.UnPack(ref reader, out t21_);
                    Ipm22.UnPack(ref reader, out t22_);
                    Ipm23.UnPack(ref reader, out t23_);
                    Ipm24.UnPack(ref reader, out t24_);
                    Ipm25.UnPack(ref reader, out t25_);
                    Ipm26.UnPack(ref reader, out t26_);
                    Ipm27.UnPack(ref reader, out t27_);
                    Ipm28.UnPack(ref reader, out t28_);
                    Ipm29.UnPack(ref reader, out t29_);
                    Ipm30.UnPack(ref reader, out t30_);
                    Ipm31.UnPack(ref reader, out t31_);
                    Ipm32.UnPack(ref reader, out t32_);
                t1 = t1_;
                t2 = t2_;
                t3 = t3_;
                t4 = t4_;
                t5 = t5_;
                t6 = t6_;
                t7 = t7_;
                t8 = t8_;
                t9 = t9_;
                t10 = t10_;
                t11 = t11_;
                t12 = t12_;
                t13 = t13_;
                t14 = t14_;
                t15 = t15_;
                t16 = t16_;
                t17 = t17_;
                t18 = t18_;
                t19 = t19_;
                t20 = t20_;
                t21 = t21_;
                t22 = t22_;
                t23 = t23_;
                t24 = t24_;
                t25 = t25_;
                t26 = t26_;
                t27 = t27_;
                t28 = t28_;
                t29 = t29_;
                t30 = t30_;
                t31 = t31_;
                t32 = t32_;
            }
        }
        #endregion
        
    }
}