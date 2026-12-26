#import <Foundation/Foundation.h>
#import <simd/simd.h>

/// An object with the properties of MetalFX that carry a matrix. The scaler that has them needs a GPU
/// that the machines of the CI do not have.
@interface Echo : NSObject
@property simd_float4x4 worldToViewMatrix;
@end

@implementation Echo

- (float)column:(NSUInteger)column row:(NSUInteger)row
{
    return self.worldToViewMatrix.columns[column][row];
}

@end

/// Whether an object raises an exception when somebody reads a property.
BOOL Throws(id target, SEL selector)
{
    @try
    {
        NSInvocation *invocation = [NSInvocation invocationWithMethodSignature:[target methodSignatureForSelector:selector]];
        invocation.selector = selector;
        [invocation invokeWithTarget:target];
        return NO;
    }
    @catch (NSException *exception)
    {
        return YES;
    }
}
