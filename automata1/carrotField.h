#ifndef CARROTFIELD_H
#define CARROTFIELD_H

#include <QVector>
#include <QPoint>
#include <QMainWindow>

class CarrotField
{
private:
    /// Размер ячейки
    const unsigned SCALE = 20;

    /// Логическая ширина морковного поля
    unsigned SizeX;
    /// Логическая высота морковного поля
    unsigned SizeY;

    /// Местоположение морковок
    QVector<QPoint> Carrots;
    /// Местоположение кустиков
    QVector<QPoint> Shrubs;
    /// Местоположение курсора
    QPoint Cursor;

    /// Местоположение норы
    QPoint Hole;

public:
    /// Кролик смотрит
    enum class FieldType {
        Carrot, Shrub, Cursor, Grass, Hole
    };

    CarrotField(unsigned pixSizeX, unsigned pixSizeY, QPoint holePos) {
        SizeX = pixSizeX / SCALE;
        SizeY = pixSizeY / SCALE;
        Hole = holePos;
    }

    /// Посадить или выкопать морковку
    void SetCarrot(unsigned pixPosX, unsigned pixPosY) {
        QPoint pos(pixPosX / SCALE, pixPosY / SCALE);
        if (!GetCarrot(pos) && !GetShrub(pos) && !GetHole(pos))
            Carrots.append(pos);
        else
            Carrots.removeOne(pos);
    }

    /// Посадить или выкопать морковку
    void SetCarrot(QPoint pos) {
        if (!GetCarrot(pos) && !GetShrub(pos) && !GetHole(pos))
            Carrots.append(pos);
        else
            Carrots.removeOne(pos);
    }

    /// Посмотреть, есть ли морковка
    bool GetCarrot(QPoint pos) {
        return Carrots.contains(pos);
    }

    /// Посадить или выкопать кустик
    void SetShrub(unsigned pixPosX, unsigned pixPosY) {
        QPoint pos(pixPosX / SCALE, pixPosY / SCALE);
        if (!GetShrub(pos) && !GetCarrot(pos) && !GetHole(pos))
            Shrubs.append(pos);
        else
            Shrubs.removeOne(pos);
    }

    /// Посадить или выкопать кустик
    void SetShrub(QPoint pos) {
        if (!GetShrub(pos) && !GetCarrot(pos) && !GetHole(pos))
            Shrubs.append(pos);
        else
            Shrubs.removeOne(pos);
    }

    /// Посмотреть, есть ли кустик
    bool GetShrub(QPoint pos) {
        return Shrubs.contains(pos);
    }

    /// Установка курсорчика
    void SetCursor(unsigned pixPosX, unsigned pixPosY) {
        QPoint pos(pixPosX / SCALE, pixPosY / SCALE);
        if (!GetHole(pos))
            Cursor = pos;
    }

    /// Установка курсорчика
    void SetCursor(QPoint pos) {
        if (!GetHole(pos))
            Cursor = pos;
    }

    /// Возврат курсорчика
    bool GetCursor(QPoint pos) {
        return Cursor == pos;
    }

    /// Возврат норки
    bool GetHole(QPoint pos) {
        return Hole == pos;
    }

    /// Возврат, можно ли бежать
    /// 0 - морковка
    /// 1 - кустик или курсорчик
    /// 2 - травка
    FieldType GetWhatIsThat(QPoint pos) {
        if (Carrots.contains(pos))
            return FieldType::Carrot;
        else if (Shrubs.contains(pos))
            return FieldType::Shrub;
        else if (GetCursor(pos))
            return FieldType::Cursor;
        else if (GetHole(pos))
            return FieldType::Hole;
        else
            return FieldType::Grass;
    }

    /// Возврат, можно ли бежать
    /// 0 - морковка
    /// 1 - кустик или курсорчик
    /// 2 - травка
    unsigned GetWhatIsThat(unsigned x, unsigned y) {
        QPoint pos(x, y);
        if (Carrots.contains(pos))
            return 0;
        else if (Shrubs.contains(pos))
            return 1;
        else if (GetCursor(pos))
            return 2;
        else if (GetHole(pos))
            return 3;
        else
            return 4;
    }


    /// Вернуть масштаб
    unsigned getScale() {
        return SCALE;
    }
};

#endif // CARROTFIELD_H
