from numpy import* 

def f(x):
    return 3*(x**2 - 4) /(x - 2)
delta_x = 0.1
print( "x", "t", "f(x)")
for i in range(4):
    x = 2 + delta_x
    y = round(f(x), 4)                    
    print(x,"/t", "/t", y)
    delta_x = delta_x + 0.1