using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Metalama.Framework.Aspects;

namespace LogAspect.Aspect
{
    internal class LogAttribute : OverrideMethodAspect
    {
        public override dynamic? OverrideMethod()
        {
            Debug.WriteLine($"[진입] {meta.Target.Method.Name}");

            try
            {
                var result = meta.Proceed();
                Debug.WriteLine($"[종료] {meta.Target.Method.Name} → 반환값: {result ?? "null"}");
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[예외] {meta.Target.Method.Name} : {ex.Message}");
                return default;
            }
        }
    }
}
