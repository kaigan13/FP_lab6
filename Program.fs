open System

// ==== МОДУЛЬ МАТЕМАТИЧЕСКИХ ФУНКЦИЙ ====
module Calculator =

    let add x y = x + y
    let subtract x y = x - y
    let multiply x y = x * y
    let divide x y = if y = 0.0 then None else Some (x / y)
    let power x y = Math.Pow(x, y)
    let sqrt x = if x < 0.0 then None else Some (Math.Sqrt(x))
    let sinDeg x = Math.Sin(x * Math.PI / 180.0)
    let cosDeg x = Math.Cos(x * Math.PI / 180.0)
    let tanDeg x = Math.Tan(x * Math.PI / 180.0)


// ==== ВСПОМОГАТЕЛЬНЫЕ ФУНКЦИИ ====
let rec readValidInput prompt parseFunc errorMsg =
    printf "%s" prompt
    let input = Console.ReadLine()
    match parseFunc input with
    | Some value -> value
    | None ->
        printfn "%s" errorMsg
        readValidInput prompt parseFunc errorMsg  // рекурсия вместо цикла


let parseTwoNumbers (input: string) =
    let parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
    if parts.Length = 2 then
        match Double.TryParse(parts.[0]), Double.TryParse(parts.[1]) with
        | (true, x), (true, y) -> Some (x, y)
        | _ -> None
    else None

let parseOneNumber (input: string) =
    match Double.TryParse(input) with
    | true, x -> Some x
    | _ -> None


// ==== МЕНЮ ====
let showMenu () =
    printfn "\nВот список операций:"
    printfn "1. Сложение"
    printfn "2. Вычитание"
    printfn "3. Умножение"
    printfn "4. Деление"
    printfn "5. Возведение в степень"
    printfn "6. Квадратный корень"
    printfn "7. Синус"
    printfn "8. Косинус"
    printfn "9. Тангенс"
    printfn "0. Выход"
    printf "Быстрее пиши операцию, никто тебя ждать не будет: "


// ==== ОСНОВНАЯ РЕКУРСИЯ ====
let rec main () =
    showMenu ()
    match Console.ReadLine() with
    | "1" ->
        let (x, y) =
            readValidInput
                "Два числа через пробел: "
                parseTwoNumbers
                "Внимательнее. Нужно ввести ДВА числа."
        printfn "Результат: %.2f" (Calculator.add x y)
        main ()

    | "2" ->
        let (x, y) =
            readValidInput
                "Два числа через пробел: "
                parseTwoNumbers
                "ДВААА числа через пробел!"
        printfn "Результат: %.2f" (Calculator.subtract x y)
        main ()

    | "3" ->
        let (x, y) =
            readValidInput
                "Два числа через пробел: "
                parseTwoNumbers
                "ДВА. ЧИСЛА. ЧЕРЕЗ. ПРОБЕЛ."
        printfn "Результат: %.2f" (Calculator.multiply x y)
        main ()

    | "4" ->
        let (x, y) =
            readValidInput
                "Два числа через пробел: "
                parseTwoNumbers
                "Я не буду это делить, надо было читать внимательнее."
        match Calculator.divide x y with
        | Some r -> printfn "Результат: %.2f" r
        | None -> printfn "Если ты не в курсе, на ноль делить нельзя."
        main ()

    | "5" ->
        let (x, y) =
            readValidInput
                "Введите число и степень через пробел: "
                parseTwoNumbers
                "Все, я такое считать не буду. ДВА ЧИСЛА!!!"
        printfn "Результат: %.4f" (Calculator.power x y)
        main ()

    | "6" ->
        let x =
            readValidInput
                "Введите одно число: "
                parseOneNumber
                "Читай внимательнее: нужно ввести ОДНО/1/ONE/UNO число."
        match Calculator.sqrt x with
        | Some r -> printfn "Результат: %.2f" r
        | None -> printfn "Какой, по-твоему, будет корень из отрицательного числа??"
        main ()

    | "7" ->
        let x =
            readValidInput
                "Введите угол (в градусах): "
                parseOneNumber
                "Это не число..."
        printfn "sin(%.2f°) = %.4f" x (Calculator.sinDeg x)
        main ()

    | "8" ->
        let x =
            readValidInput
                "Введите угол (в градусах): "
                parseOneNumber
                "Это что написано? Я не буду считать."
        printfn "cos(%.2f°) = %.4f" x (Calculator.cosDeg x)
        main ()

    | "9" ->
        let x =
            readValidInput
                "Введите угол (в градусах): "
                parseOneNumber
                "Ты в курсе, что градусы записываются числом?"
        printfn "tan(%.2f°) = %.4f" x (Calculator.tanDeg x)
        main ()

    | "0" ->
        printfn "\nПрограмма завершена. Пожалуйста, не выбирай нас в следующий раз😇"

    | _ ->
        printfn "Куда ты жмаешь? Введи цифры ИЗ СПИСКА."
        main ()



// ==== ТОЧКА ВХОДА ====
printfn "👎👎👎Немного aggressive калькулятор👎👎👎"
main ()





