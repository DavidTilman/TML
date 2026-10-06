machine to_end {
    while read != _ { move R }
}

machine to_start {
    while read != _ { move L }
    move R
}


machine validate {
    if read = _ { reject }

    label check:
    if read in [0 1] {
        move R
        goto check
    } else if read = # {
        reject
    }

    move L           // back onto the last digit, so to_start has digits to walk over
    call to_start
}

machine increment {
    call validate
    call to_end
    move L

    while read = 1 {
        write 0
        move L
    }
    write 1        
    call to_start
    accept
}

main increment
